# Piano di prova 1.19.0

Prove delle novità della 1.19.0 (D-089), le prove ancora aperte della [1.18.0](TEST-PLAN-1.18.0.md) (che richiama 1.17.0 e 1.16.0), e la regressione completa di [TEST-REGRESSION.md](TEST-REGRESSION.md). Il piano passa alla versione successiva finché tutte le prove non sono confermate.

Compilare con `build.cmd`. Nel titolo deve comparire `viBro 1.19.0 (…)`. Serve `ffmpeg.exe` accanto a `viBro.exe`. Usare copie dei video; per le prove servono almeno tre video con lo stesso formato (per esempio parti della stessa registrazione o estratti F9 dello stesso file) e uno con un formato diverso.

## Unione (F8)
- [ ] Selezionare con Ctrl + clic tre video dello stesso formato **non** nell'ordine dell'elenco (per esempio il terzo, poi il primo, poi il secondo) e premere F8: la conferma elenca i video nell'ordine dei clic, con la durata totale e il formato; il nome proposto è il nome del **primo cliccato** + `+new-` + la data di oggi `aaaaMMgg` (es. `clip+new-20261210`), con l'estensione del primo video a destra.
- [ ] *Join*: compare l'avanzamento (con file lunghi) e alla fine il messaggio di conferma; il nuovo file compare nell'elenco in dissolvenza; riprodotto, contiene i tre video nell'ordine scelto, con audio, e la durata è la somma.
- [ ] I file originali sono invariati (dimensione e data).
- [ ] F8 di nuovo con la stessa selezione: il nome proposto finisce con `-2`.
- [ ] Nella conferma, cambiare il nome in uno già esistente o con un carattere non valido (`?`): messaggio in rosso, la finestra resta aperta. Esc / *Cancel*: nessun file scritto, messaggio *Join cancelled.*
- [ ] Con un file lungo (o in rete), *Cancel* nell'avanzamento: nessun file parziale rimane nella cartella.
- [ ] Selezione con un video di formato diverso (altra risoluzione o codec): messaggio che indica il file diverso e i due formati; nessun file scritto.
- [ ] Con un solo video selezionato: messaggio nella barra di stato, nulla accade. Senza `ffmpeg.exe`: messaggio *Join not available*, e Ctrl+F2 lo indica.
- [ ] Shift + clic per un intervallo e Ctrl+A: l'unione segue l'ordine dell'elenco.
- [ ] Ctrl+F2 mostra la riga di F8. Con `[Keys] Join=Shift+F8` nel file `.ini` funziona Shift+F8 e non più F8.
- [ ] Un file MKV e una cartella in rete (unità mappata o `\\server\share`): l'unione funziona anche lì.

## Versioni precedenti e regressione
- [ ] Tutte le prove di [TEST-PLAN-1.18.0.md](TEST-PLAN-1.18.0.md), comprese quelle della 1.17.0 e della 1.16.0 che richiama.
- [ ] Tutte le prove di [TEST-REGRESSION.md](TEST-REGRESSION.md).
