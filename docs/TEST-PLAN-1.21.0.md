# Piano di prova 1.21.0

Prove delle novità della 1.21.0 (D-091), le prove ancora aperte della [1.20.0](TEST-PLAN-1.20.0.md) (che richiama 1.19.0 … 1.16.0), e la regressione completa di [TEST-REGRESSION.md](TEST-REGRESSION.md). Il piano passa alla versione successiva finché tutte le prove non sono confermate.

Compilare con `build.cmd`. Nel titolo deve comparire `viBro 1.21.0 (…)`.

## Dati tecnici nella galleria F10
- [ ] F10 su una cartella con video H.264: ogni riga mostra `nome.mp4 - Resolution: 1280x720 - Codec: H264 - MPEG-4 AVC` (risoluzione reale del file); finché il file non è letto si vede solo il nome, senza ` - `.
- [ ] Video HEVC: `Codec: HEVC - H.265`; se disponibili, anche AVI (`MPEG4 - MPEG-4 Part 2` o `MSMPEG4V3 - MS MPEG-4 v3`), WebM/MKV VP9 o AV1, WMV.
- [ ] Un MP4 o MKV con copertina: la risoluzione è quella del video, non dell'immagine di copertina.
- [ ] Nome molto lungo con la finestra stretta: il nome si accorcia con `…`, i dati tecnici e la durata a destra restano interi.
- [ ] F10 di nuovo sulla stessa cartella (immagini dalla memoria): i dati compaiono subito.
- [ ] F12: il tooltip di una striscia mostra `nome · Resolution: … - Codec: … · durata`.
- [ ] Un file non leggibile: la riga mostra l'errore come prima, senza dati tecnici.

## Tasti nei menu e nei tooltip
- [ ] Con i tasti predefiniti: tasto destro sul video → *Delete* `Del / R`, *Move...* `W`, *Move to …* `Shift+W`, *Copy...* `C`, *Copy to …* `Shift+C`; lo stesso nel menu delle gallerie. Tooltip: *Play (Space, or click on the video)* / *Pause (…)*, *Mute (M)* / *Unmute (M)*, barra del percorso *… (or Ctrl+L) … Backspace: parent folder.*
- [ ] In `viBro.ini` `[Keys]` con viBro chiuso: `Delete=K`, `Move=Ctrl+M`, `PlayPause=P`, `Mute=none`, `FocusPath=Ctrl+G`. Riaprire: il menu mostra `K` e `Ctrl+M`, i tooltip *Play (P, or click on the video)*, *Mute* senza tasto, *(or Ctrl+G)*; Ctrl+F2 mostra gli stessi tasti. Poi rimettere i valori predefiniti.

## Versioni precedenti e regressione
- [ ] Tutte le prove di [TEST-PLAN-1.20.0.md](TEST-PLAN-1.20.0.md), comprese quelle di 1.19.0, 1.18.0, 1.17.0 e 1.16.0 che richiama (in 1.16.0 il formato atteso è ora quello della 1.21.0).
- [ ] Tutte le prove di [TEST-REGRESSION.md](TEST-REGRESSION.md).
