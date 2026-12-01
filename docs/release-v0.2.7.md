## English

Windows x64 release adding a visible **Add app…** button.

- Choose one or more `.exe` files through the native file picker, including apps that are currently closed.
- Selected apps appear under **Remembered apps**, with automatic protection enabled. Selecting an executable does not launch it; its windows are protected when detected, without another **Apply selection** step.
- Existing running-app checkboxes and the optional **Chat apps only** filter remain available. Turn that filter off to see other detected apps.
- English/Italian instructions and screenshots show the new control. Dark/light themes, tray controls and recovery after forced termination are retained.

Download [the portable ZIP](https://github.com/flavio92fs/StreamPrivacy/releases/download/v0.2.7/StreamPrivacy-0.2.7-win-x64-portable.zip) or [the offline setup EXE](https://github.com/flavio92fs/StreamPrivacy/releases/download/v0.2.7/StreamPrivacy-0.2.7-win-x64-setup.exe) and check the attached `SHA256SUMS.txt`. Binaries are unsigned. Source and the original icon use the MIT license.

**Privacy:** no telemetry, analytics, outgoing network connections, update checks or information sent to developers. App choices and recovery information stay on your computer. See [PRIVACY.md](https://github.com/flavio92fs/StreamPrivacy/blob/main/PRIVACY.md).

**Capture compatibility still depends on the target app, Windows and the capture method.** Adding a file does not bypass x64 restrictions or certify OBS/Discord compatibility. Select the executable that owns the windows; launchers may start another process. For a Store app whose executable cannot be selected, open it and use its detected row. Check the actual shared video before sharing private content.

Forced-exit recovery remains subject to the limits described in the README: if both processes are terminated, recovery waits for the next start; inaccessible apps may require a full restart. Restored windows can become visible in an ongoing capture, so stop sharing before intentionally restoring or exiting.

## Italiano

Versione per Windows x64 con il pulsante visibile **Aggiungi app…**.

- Scegli uno o più file `.exe` dalla finestra di selezione di Windows, anche se le app sono chiuse.
- Le app scelte compaiono in **App memorizzate**, con la protezione automatica attivata. Selezionare un eseguibile non lo avvia: le sue finestre vengono protette quando rilevate, senza un ulteriore passaggio su **Applica selezione**.
- Restano disponibili le spunte per le app già aperte e il filtro facoltativo **Solo app di chat**. Disattiva quel filtro per vedere anche le altre app rilevate.
- Istruzioni e screenshot in inglese e italiano mostrano il nuovo comando. Restano disponibili temi scuro/chiaro, comandi vicino all'orologio e recupero dopo una terminazione forzata.

Scarica [lo ZIP portable](https://github.com/flavio92fs/StreamPrivacy/releases/download/v0.2.7/StreamPrivacy-0.2.7-win-x64-portable.zip) oppure [l'installer offline EXE](https://github.com/flavio92fs/StreamPrivacy/releases/download/v0.2.7/StreamPrivacy-0.2.7-win-x64-setup.exe) e verifica `SHA256SUMS.txt` allegato. I binari non sono firmati digitalmente. Codice e icona originale sono distribuiti con licenza MIT.

**Riservatezza:** nessuna telemetria, analisi di utilizzo, connessione di rete in uscita, ricerca di aggiornamenti o informazione inviata agli sviluppatori. Le app scelte e le informazioni di recupero restano sul tuo computer. Dettagli in [PRIVACY.md](https://github.com/flavio92fs/StreamPrivacy/blob/main/PRIVACY.md).

**La compatibilità con la cattura dipende ancora dall'app, da Windows e dal metodo usato.** Aggiungere un file non supera il requisito x64 e non certifica la compatibilità OBS/Discord. Scegli l'eseguibile a cui appartengono le finestre: i launcher possono avviare un altro processo. Per un'app Store di cui non riesci a selezionare l'eseguibile, aprila e usa la sua riga rilevata. Prima di condividere contenuti privati, controlla il video effettivamente trasmesso.

Il recupero dopo una chiusura forzata mantiene i limiti descritti nel README: se entrambi i processi vengono terminati, il recupero attende l'avvio successivo; le app non accessibili possono richiedere un riavvio completo. Le finestre ripristinate possono tornare visibili in una cattura attiva: interrompi la condivisione prima di ripristinare le protezioni o uscire volontariamente.
