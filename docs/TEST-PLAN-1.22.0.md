# Piano di prova 1.22.0

Prove delle novità della 1.22.0 (D-093), le prove ancora aperte della [1.21.0](TEST-PLAN-1.21.0.md) (che richiama 1.20.0 … 1.16.0), e la regressione completa di [TEST-REGRESSION.md](TEST-REGRESSION.md). Il piano passa alla versione successiva finché tutte le prove non sono confermate.

Compilare con `build.cmd`. Nel titolo deve comparire `viBro 1.22.0 (…)`. Usare copie dei video per i contrassegni.

## Colonne dell'elenco
- [ ] Aprendo una cartella, *Size* e *Date modified* sono larghe quanto il testo (né tagliato né con molto spazio vuoto) e stanno contro il bordo destro dell'elenco; *Name* occupa il resto. Nessuna barra di scorrimento orizzontale.
- [ ] Una cartella con file da pochi KB e altri di diversi GB (o `1,234.5 GB`): *Size* è abbastanza larga per il valore più lungo anche se quella riga non è a schermo (scorrere fino in fondo).
- [ ] Ridimensionare la finestra e spostare il divisore tra albero ed elenco: *Name* si allarga e si restringe, *Size* e *Date* restano attaccate a destra; con una finestra molto stretta *Name* non scende sotto ~120 px (allora compare la barra orizzontale).
- [ ] Una cartella con pochi file (nessuna barra verticale) e una con molti (barra verticale): in entrambe le colonne arrivano esattamente al bordo, senza spazio vuoto né barra orizzontale.
- [ ] Trascinare il bordo di *Size* o *Date*: *Name* cede o prende la differenza. Il trascinamento resta finché non si cambia cartella, si preme F5 o si cambia font; dopo un riavvio le colonne sono di nuovo automatiche.
- [ ] Pulsante *Aa*: un font più grande (es. 16) e uno più piccolo: *Size* e *Date* si adattano al nuovo testo.
- [ ] Tema chiaro e scuro: stesse larghezze, testo non tagliato.

## Uscita dallo schermo intero
- [ ] Caricare un video a metà di un elenco lungo, schermo intero, passare con D / E (o la rotella) a un video più avanti, uscire con Esc: il video caricato è la **prima riga visibile** dell'elenco. Lo stesso uscendo con doppio clic e con F11.
- [ ] Con uno degli ultimi video dell'elenco: l'elenco arriva in fondo e il video caricato è visibile (non può salire in cima).
- [ ] Con un filtro che nasconde il video caricato: nessun errore, l'elenco resta dov'era.

## Clic centrale sulla barra temporale
- [ ] A finestra normale, clic centrale sulla barra temporale: la riga del video caricato diventa rossa e si carica il successivo, come con il clic centrale sul video; il cursore della barra **non** salta nel punto cliccato.
- [ ] Di nuovo sul video contrassegnato: il contrassegno sparisce e il video resta caricato.
- [ ] A schermo intero, nella fascia in basso: stesso comportamento.
- [ ] Clic sinistro e trascinamento sulla barra funzionano come prima.

## Versioni precedenti e regressione
- [ ] Tutte le prove di [TEST-PLAN-1.21.0.md](TEST-PLAN-1.21.0.md), comprese quelle delle versioni che richiama.
- [ ] Tutte le prove di [TEST-REGRESSION.md](TEST-REGRESSION.md).
