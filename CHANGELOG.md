# Changelog

## 0.2.7 — 2026-12-01

- Add an explicit **Add app…** button with a native multi-select executable picker, available from either app tab.
- Remember selected apps even while closed, reveal their saved rules immediately and enable automatic protection without launching them.
- Retain the running-app checkbox workflow and clarify the optional chat-app filter, launcher paths and Store-app selection.
- Update English/Italian instructions and screenshots for the new control; keep capture compatibility limits and offline privacy behavior unchanged.
- Include portable and offline installer packages, with the forced-exit recovery introduced in 0.2.6.

## 0.2.6 — 2026-11-22

- Add a separate local recovery process that attempts to restore this session's window settings if the main process crashes or is forcibly terminated.
- Save original settings and validated window/process identities in an atomic local XML journal before applying capture exclusion; check abandoned journals at the next start if the recovery process was also terminated.
- Preserve pre-existing protections and verify session markers rather than clearing capture exclusion from unrelated windows.
- Document local recovery files, remaining failure cases, recovery for old versions and the possibility that restored windows become visible in an ongoing stream.
- Keep English/Italian documentation, portable and offline installer packages, and no telemetry or outgoing network connections.

## 0.2.5 — 2026-11-13

- Add a genuine English/Italian interface, a saved language selector and `--language en` / `--language it` launch options.
- Show the English interface in the English README and the Italian interface in the Italian README.
- Publish v0.2.5 as a regular GitHub release with portable and installer packages.
- Keep the existing offline behavior, local-only preferences and explicit app/capture-method compatibility limits.

## 0.2.4 — 2026-11-13

- Add a dark interface, a light-theme option and saved theme preferences.
- Include Signal and more known chat clients in the convenience filter; show all detected apps by default for new profiles.
- Add true portable profiles using `portable.flag` and adjacent `Data/settings.xml`.
- Provide an offline, per-user installer with uninstallation support.
- Publish English and Italian documentation, an explicit privacy statement, MIT license and release checksums.
- Avoid reading window titles during normal operation. Explicit development tests can inspect titles to locate demonstration windows.

This is an experimental compatibility release. App detection and a successful Windows API response do not guarantee exclusion from every capture method.

## Earlier development versions

- 0.2.3: restore the main window after minimizing, hiding or moving it off-screen; add tray recovery.
- 0.2.2: make the public capture-test window protect itself automatically.
- 0.2.1: add multiple app checkboxes and stable, flicker-free refresh.
- 0.2.0: remember selected apps, watch for new windows and add startup/tray support.
