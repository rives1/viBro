# Piano di prova 1.18.0

Prove delle novità della 1.18.0 (D-088), le prove ancora aperte della [1.17.0](TEST-PLAN-1.17.0.md) e della [1.16.0](TEST-PLAN-1.16.0.md), e la regressione completa di [TEST-REGRESSION.md](TEST-REGRESSION.md). Il piano passa alla versione successiva finché tutte le prove non sono confermate.

Compilare con `build.cmd`. Nel titolo deve comparire `viBro 1.18.0 (…)`. Usare copie dei video.

## Tasto X
- [ ] Con l'elenco attivo e un video caricato, X: la riga del video caricato diventa rossa e si carica il video successivo visibile, con lo stesso stato Play/Pause (come il clic centrale).
- [ ] X su un video già contrassegnato: il contrassegno sparisce e il video resta caricato.
- [ ] Lo stesso con lo stato attivo sul video e a schermo intero.
- [ ] Sull'ultimo video visibile: viene contrassegnato e resta caricato (non riparte dall'inizio).
- [ ] Scrivendo una `x` nella casella del filtro o nella barra del percorso non viene contrassegnato nulla.
- [ ] Ctrl+F2 mostra la riga del tasto X. Con `[Keys] ToggleMark=K` nel file `.ini`, funziona K e non più X.
- [ ] Dopo alcuni contrassegni con X, *Delete marked files* dal menu del tasto destro conta gli stessi file.

## Versioni precedenti e regressione
- [ ] Tutte le prove di [TEST-PLAN-1.17.0.md](TEST-PLAN-1.17.0.md), comprese quelle della 1.16.0 che richiama.
- [ ] Tutte le prove di [TEST-REGRESSION.md](TEST-REGRESSION.md).
