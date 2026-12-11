# Piano di prova 1.20.0

Prove delle novità della 1.20.0 (D-090), le prove ancora aperte della [1.19.0](TEST-PLAN-1.19.0.md) (che richiama 1.18.0, 1.17.0 e 1.16.0), e la regressione completa di [TEST-REGRESSION.md](TEST-REGRESSION.md). Il piano passa alla versione successiva finché tutte le prove non sono confermate: ora le richiama il [piano 1.21.0](TEST-PLAN-1.21.0.md).

Compilare con `build.cmd`. Nel titolo deve comparire `viBro 1.20.0 (…)`.

## Font delle liste
- [ ] Accanto a *Theme* c'è il pulsante *Aa* con il tooltip *Font of the file list and the folder tree*; un clic apre *Font of the lists* con il font attuale selezionato (*(Default)* la prima volta) e la dimensione attuale (*Default*).
- [ ] Scrivendo nella casella in alto l'elenco dei font si restringe (es. `cons` → Consolas); *(Default)* resta in cima.
- [ ] Scegliendo un font l'anteprima e, subito, elenco dei file e albero cambiano font (intestazioni comprese); lo stesso per la dimensione scelta dall'elenco o scritta (es. `16`, `12,5`). Le righe si adattano: con 20 sono più alte, nessun testo tagliato; icone e simbolo ▶/❚❚ restano corretti; la riga del video caricato resta in grassetto e le righe contrassegnate rosse.
- [ ] Una dimensione non valida (`3`, `abc`): messaggio in rosso, OK non chiude.
- [ ] *Cancel* o Esc: le liste tornano al font di prima. *OK*: messaggio nella barra di stato.
- [ ] Il font resta dopo il cambio di tema (Light / Dark) e dopo la chiusura e riapertura di viBro (`[Appearance] ListFont` / `ListFontSize` in `viBro.ini`).
- [ ] *(Default)* e *Default*: le liste tornano come nella 1.19.0; nel file `.ini` le due chiavi sono vuote.
- [ ] Con `ListFont=FontInesistente` scritto a mano nel file: avviso all'avvio, font predefinito.
- [ ] Il filtro (Ctrl+F) evidenzia ancora le parti trovate con il nuovo font; la selezione multipla e F8 funzionano come prima.

## Versioni precedenti e regressione
- [ ] Tutte le prove di [TEST-PLAN-1.19.0.md](TEST-PLAN-1.19.0.md), comprese quelle di 1.18.0, 1.17.0 e 1.16.0 che richiama.
- [ ] Tutte le prove di [TEST-REGRESSION.md](TEST-REGRESSION.md).
