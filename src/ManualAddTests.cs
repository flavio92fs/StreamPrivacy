using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;

namespace StreamPrivacy
{
    // Exercises the same positive-selection path used by the native file picker,
    // using only copied demo executables and a separate local settings profile.
    internal static class ManualAddTests
    {
        internal static int Run(string report)
        {
            List<string> lines = new List<string>();
            List<Process> children = new List<Process>();
            MainForm form = null;
            string fixture = Path.Combine(Path.GetDirectoryName(Path.GetFullPath(report)), "ma-" + Guid.NewGuid().ToString("N").Substring(0, 10));
            try
            {
                Directory.CreateDirectory(fixture);
                string first = CopyDemo(fixture, "ManualA.exe");
                string second = CopyDemo(fixture, "ManualB.exe");
                string existing = CopyDemo(fixture, "Existing.exe");
                string staged = CopyDemo(fixture, "Staged.exe");
                string queued = CopyDemo(fixture, "Queued.exe");
                string rejected = CopyDemo(fixture, "Rejected.exe");
                File.Copy(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "PrivacyHook64.dll"), Path.Combine(fixture, "PrivacyHook64.dll"));
                File.WriteAllText(Path.Combine(fixture, "portable.flag"), "Isolated manual-add test fixture.");
                string settingsPath = Path.Combine(fixture, "settings.xml");
                SettingStore store = new SettingStore(settingsPath);
                AppSettings initial = new AppSettings();
                initial.ChatOnly = true; initial.AutoProtect = false; initial.Language = "en";
                initial.AddApp(existing); store.Save(initial);
                form = new MainForm(false, store, "en"); form.Start(false);
                MainForm active = form;
                Idle(form);
                Button add = (Button)FindNamed(form, "addAppButton");
                TabControl tabs = FindTabs(form);
                if (add.Text != "Add app…" || !add.Visible || !add.Enabled || tabs == null)
                    throw new Exception("A visible, enabled English Add app button was not found.");
                AssertToolbar(add);

                form.AddApplications(new string[] { first, second, first.ToUpperInvariant() });
                PumpUntil(delegate { return store.Load().ContainsApp(first) && store.Load().ContainsApp(second) && !Field<bool>(active, "busy"); }, "Closed-app selections were not saved.");
                AppSettings saved = store.Load();
                if (saved.ProtectedApps.Count != 3 || !saved.ContainsApp(existing) || !saved.AutoProtect || !saved.ChatOnly)
                    throw new Exception("Manual addition lost existing choices, duplicates were retained, or automatic protection was not enabled.");
                ListView remembered = Field<ListView>(form, "savedApps");
                if (tabs.SelectedIndex != 1 || remembered.Items.Count != 3 || remembered.SelectedItems.Count != 1)
                    throw new Exception("The remembered-apps tab did not show the new closed-app rules.");
                foreach (WindowItem item in MainForm.EnumerateWindows())
                    if (String.Equals(item.ExecutablePath, first, StringComparison.OrdinalIgnoreCase) || String.Equals(item.ExecutablePath, second, StringComparison.OrdinalIgnoreCase))
                        throw new Exception("Adding a closed executable unexpectedly opened its window.");
                if (!add.Visible || !add.Enabled) throw new Exception("Add app button disappeared on the remembered-apps tab.");
                lines.Add("PASS: visible Add app command saves multiple closed executables, deduplicates paths, preserves prior rules, enables automation and opens the remembered-apps tab without launching the selected apps.");

                Process firstProcess = StartDemo(first, children);
                WindowItem firstWindow = null;
                PumpUntil(delegate {
                    firstWindow = DemoWindow(firstProcess);
                    return firstWindow != null && AffinityIs(firstWindow.Handle, 0x11) && !Field<bool>(active, "busy");
                }, "A manually added non-chat demo was not protected automatically after it opened.");
                if (!store.Load().ChatOnly) throw new Exception("Manual addition unexpectedly disabled the chat filter.");
                lines.Add("PASS: a non-chat executable added while closed receives exclusion automatically when started, even with Chat apps only enabled; no Apply selection click is required.");

                Process stagedProcess = StartDemo(staged, children);
                Field<CheckBox>(form, "chatOnly").Checked = false;
                tabs.SelectedIndex = 0;
                ListView live = Field<ListView>(form, "windows");
                ListViewItem stagedRow = null;
                PumpUntil(delegate { stagedRow = FindPath(live, staged); return stagedRow != null && !Field<bool>(active, "busy"); }, "Unrelated demo row did not appear.");
                stagedRow.Checked = true;
                string[] pending = new string[] { queued };
                Invoke(form, "RefreshWindows");
                if (!Field<bool>(form, "busy")) throw new Exception("Background refresh was not active for the queued-add regression.");
                form.AddApplications(pending);
                pending[0] = staged;
                PumpUntil(delegate { return store.Load().ContainsApp(queued) && !Field<bool>(active, "busy") && Field<Queue<Action>>(active, "pendingActions").Count == 0; }, "Manual addition during a scan was lost.");
                if (store.Load().ContainsApp(staged) || !FindPath(live, staged).Checked || !Field<Dictionary<string, bool>>(form, "stagedApps")[staged])
                    throw new Exception("Queued addition used a mutable caller array or changed unrelated staged checkboxes.");
                WindowItem stagedWindow = DemoWindow(stagedProcess);
                if (stagedWindow == null || !AffinityIs(stagedWindow.Handle, 0)) throw new Exception("Unapplied unrelated checkbox was protected by manual addition.");
                lines.Add("PASS: adding during a real background scan queues an immutable path snapshot and preserves unrelated, unapplied checkbox changes.");

                Idle(form);
                string beforeInvalid = File.ReadAllText(settingsPath);
                form.AddApplications(new string[] { rejected, Path.Combine(fixture, "Missing.exe") });
                AssertRejected(form, store, rejected, settingsPath, beforeInvalid, "missing file in a batch");
                string textFile = Path.Combine(fixture, "not-an-app.txt"); File.WriteAllText(textFile, "Harmless invalid selection.");
                form.AddApplications(new string[] { textFile });
                AssertRejected(form, store, rejected, settingsPath, beforeInvalid, "non-executable selection");
                form.AddApplications(new string[] { "relative.exe" });
                AssertRejected(form, store, rejected, settingsPath, beforeInvalid, "relative executable path");
                lines.Add("PASS: invalid, missing and relative selections reject the entire batch before changing saved rules.");

                Field<CheckBox>(form, "automatic").Checked = false;
                Idle(form);
                string beforeFailure = File.ReadAllText(settingsPath);
                using (FileStream locked = new FileStream(settingsPath, FileMode.Open, FileAccess.Read, FileShare.None))
                    form.AddApplications(new string[] { rejected });
                AppSettings inMemory = Field<AppSettings>(form, "settings");
                if (inMemory.ContainsApp(rejected) || inMemory.AutoProtect || Field<CheckBox>(form, "automatic").Checked || Field<ToolStripMenuItem>(form, "trayAutomatic").Checked)
                    throw new Exception("A failed settings save left partially applied in-memory rules or automatic protection enabled.");
                if (!Field<bool>(form, "statusError") || File.ReadAllText(settingsPath) != beforeFailure || store.Load().ContainsApp(rejected))
                    throw new Exception("Save failure was hidden or changed the existing settings file.");
                lines.Add("PASS: a real settings-file lock causes a visible save error and rolls back app rules and automatic-protection state without overwriting the original file.");

                LanguagePicker language = (LanguagePicker)FindNamed(form, "languageSelector");
                CheckBox theme = (CheckBox)FindNamed(form, "themeToggle");
                form.Size = form.MinimumSize;
                foreach (string choice in new string[] { "Italiano", "English" })
                {
                    language.SelectedItem = choice;
                    Application.DoEvents();
                    string expected = choice == "Italiano" ? "Aggiungi app…" : "Add app…";
                    if (add.Text != expected) throw new Exception("Add app caption was not translated to " + choice + ".");
                    foreach (bool dark in new bool[] { false, true })
                    {
                        theme.Checked = dark; Application.DoEvents();
                        AssertToolbar(add);
                        if (Math.Abs(add.ForeColor.GetBrightness() - add.BackColor.GetBrightness()) < 0.25)
                            throw new Exception("Add app label lacks contrast in the selected theme.");
                    }
                    tabs.SelectedIndex = 0; if (!add.Visible || !add.Enabled) throw new Exception("Add app is unavailable on the open-apps tab.");
                    tabs.SelectedIndex = 1; if (!add.Visible || !add.Enabled) throw new Exception("Add app is unavailable on the remembered-apps tab.");
                }
                lines.Add("PASS: real English/Italian Add app captions remain visible with contrasting dark/light colors on both tabs at the minimum window size.");

                form.RequestExit(); PumpUntil(delegate { return active.IsDisposed; }, "Manual-add test controller did not exit.");
                if (!AffinityIs(firstWindow.Handle, 0) || !AffinityIs(stagedWindow.Handle, 0)) throw new Exception("Exiting did not restore the manually selected demo or changed the unrelated demo.");
                lines.Add("PASS: normal exit restores the manually selected live demo and leaves the unrelated demo unprotected.");
                lines.Add("NOT TESTED: native file-picker interaction or actual Discord/OBS output. The same AddApplications path used after file selection was exercised with isolated executables and settings; no real user app or startup registration was changed.");
                File.WriteAllLines(report, lines.ToArray());
                return 0;
            }
            catch (Exception error)
            {
                lines.Add("FAIL: " + error); File.WriteAllLines(report, lines.ToArray()); return 1;
            }
            finally
            {
                if (form != null && !form.IsDisposed)
                {
                    form.RequestExit(); DateTime deadline = DateTime.UtcNow.AddSeconds(5);
                    while (!form.IsDisposed && DateTime.UtcNow < deadline) { Application.DoEvents(); Thread.Sleep(25); }
                }
                foreach (Process child in children)
                {
                    try { child.CloseMainWindow(); if (!child.WaitForExit(2000)) { child.Kill(); child.WaitForExit(2000); } } catch (Exception) { }
                    child.Dispose();
                }
            }
        }

        private static string CopyDemo(string fixture, string name)
        {
            string path = Path.Combine(fixture, name); File.Copy(Application.ExecutablePath, path); return path;
        }
        private static Process StartDemo(string path, List<Process> children)
        {
            Process process = Process.Start(new ProcessStartInfo(path, "--demo") { UseShellExecute = false, WindowStyle = ProcessWindowStyle.Hidden });
            children.Add(process); return process;
        }
        private static WindowItem DemoWindow(Process child)
        {
            foreach (WindowItem item in MainForm.EnumerateWindows(true))
                if (item.Pid == child.Id && item.Title == "Stream Privacy - finestra di prova") return item;
            return null;
        }
        private static bool AffinityIs(IntPtr handle, uint expected)
        {
            uint actual; return Native.GetWindowDisplayAffinity(handle, out actual) && actual == expected;
        }
        private static void AssertRejected(MainForm form, SettingStore store, string rejected, string path, string original, string context)
        {
            if (!Field<bool>(form, "statusError") || Field<AppSettings>(form, "settings").ContainsApp(rejected) || store.Load().ContainsApp(rejected) || File.ReadAllText(path) != original)
                throw new Exception("Selection did not reject safely: " + context + ".");
        }
        private static void AssertToolbar(Button add)
        {
            if (!add.Visible || !add.Parent.ClientRectangle.Contains(add.Bounds)) throw new Exception("Add app button is hidden or clipped by its toolbar.");
            foreach (Control control in add.Parent.Controls)
                if (control.Visible && !add.Parent.ClientRectangle.Contains(control.Bounds)) throw new Exception("An app-toolbar control is clipped after adding the new button.");
        }
        private static ListViewItem FindPath(ListView list, string path)
        {
            foreach (ListViewItem row in list.Items)
            {
                AppRow app = row.Tag as AppRow;
                if (app != null && String.Equals(app.Path, path, StringComparison.OrdinalIgnoreCase)) return row;
            }
            return null;
        }
        private static Control FindNamed(Control root, string name)
        {
            Control[] matches = root.Controls.Find(name, true);
            if (matches.Length != 1) throw new Exception("Expected one control named " + name + ".");
            return matches[0];
        }
        private static TabControl FindTabs(Control root)
        {
            TabControl tabs = root as TabControl; if (tabs != null) return tabs;
            foreach (Control control in root.Controls) { TabControl found = FindTabs(control); if (found != null) return found; }
            return null;
        }
        private static T Field<T>(object target, string name)
        {
            return (T)target.GetType().GetField(name, BindingFlags.NonPublic | BindingFlags.Instance).GetValue(target);
        }
        private static void Invoke(object target, string name)
        {
            target.GetType().GetMethod(name, BindingFlags.NonPublic | BindingFlags.Instance).Invoke(target, null);
        }
        private static void Idle(MainForm form)
        {
            PumpUntil(delegate { return !Field<bool>(form, "busy") && Field<Queue<Action>>(form, "pendingActions").Count == 0; }, "Controller did not become idle.");
        }
        private static void PumpUntil(Func<bool> condition, string failure)
        {
            DateTime deadline = DateTime.UtcNow.AddSeconds(15);
            while (!condition())
            {
                if (DateTime.UtcNow > deadline) throw new Exception(failure);
                Application.DoEvents(); Thread.Sleep(25);
            }
        }
    }
}
