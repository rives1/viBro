# Piano di prova 1.16.0

Prove delle novità della 1.16.0 (D-086), poi la regressione completa di [TEST-REGRESSION.md](TEST-REGRESSION.md). Il piano passa alla versione successiva finché tutte le prove non sono confermate.

Compilare con `build.cmd`. Nel titolo deve comparire `viBro 1.16.0 (…)`. Usare copie dei video per elimina e sposta. Serve `ffmpeg.exe` accanto a `viBro.exe` per le gallerie. Per avere il menu più lungo, fare prima uno spostamento e una copia, così compaiono anche *Move to …* e *Copy to …*.

## Menu del tasto destro a schermo intero
- [ ] A schermo intero, tasto destro **vicino al bordo basso** dello schermo: il menu si apre (sopra il puntatore) e **resta aperto**; un clic su una voce la esegue, Esc o un clic fuori lo chiudono senza fare nulla.
- [ ] Lo stesso **vicino al bordo destro** e **nell'angolo in basso a destra**.
- [ ] In nessun caso il rilascio del tasto destro esegue una voce da solo (in particolare *Delete*, che dal menu del video non chiede conferma).
- [ ] Al centro dello schermo e a finestra normale il menu funziona come prima; il menu compare senza ritardi percepibili.
- [ ] Con il menu aperto a schermo intero, aspettare 5 s muovendo il mouse sopra le voci: il puntatore resta visibile. Chiuso il menu, dopo 2 s senza movimento fascia e puntatore spariscono come prima.
- [ ] Tasto destro trascinato a sinistra/destra (spostamento nel tempo) e tasto destro + rotella (cambio video) non aprono il menu, come prima.
- [ ] Gallerie: tasto destro su una riga vicino al bordo basso dello schermo: il menu si apre e resta aperto.

## Formato in galleria
- [ ] F10: accanto al nome di ogni video, in grigio, il formato (`HEVC 1920×1080`, `H264 1280×720` …), uguale a quello della barra di stato quando il video è caricato.
- [ ] Con un nome lungo (finestra stretta) si accorcia il nome con `…` e il formato resta visibile; la durata a destra resta.
- [ ] Un file con copertina incorporata (MP4 o MKV con immagine di copertina, se disponibile): il formato è quello del video, non della copertina.
- [ ] Chiudere e riaprire F10 sulla stessa cartella: i formati compaiono subito (memoria della galleria).
- [ ] F12: il tooltip di una striscia mostra `nome  ·  formato  ·  durata`.
- [ ] Un file che ffmpeg non legge: la riga mostra l'errore come prima, senza formato.

## Regressione
- [ ] Tutte le prove di [TEST-REGRESSION.md](TEST-REGRESSION.md).
