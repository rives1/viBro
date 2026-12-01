# Piano di prova 1.17.0

Prove delle novità della 1.17.0 (D-087), le prove ancora aperte della 1.16.0 e la regressione completa di [TEST-REGRESSION.md](TEST-REGRESSION.md). Il piano passa alla versione successiva finché tutte le prove non sono confermate.

Compilare con `build.cmd`. Usare copie di almeno tre video di dimensioni diverse. Verificare che il titolo riporti `viBro 1.17.0`.

- [ ] In finestra, caricare un video in pausa e fare clic centrale sull'immagine. La riga diventa rossa e il prossimo video visibile si carica in pausa.
- [ ] Ripetere a schermo intero con un video in riproduzione. Il prossimo video si avvia e la riga precedente risulta rossa quando si torna in finestra.
- [ ] Ricaricare un video contrassegnato e fare clic centrale. La riga riacquista il colore normale e il video rimane caricato. Provare anche sull'ultimo video, dove il contrassegno non fa ripartire l'elenco.
- [ ] Verificare i temi chiaro e scuro, la selezione di una riga rossa, F5 e il ritorno alla cartella durante la sessione. Una rinomina dall'app conserva il contrassegno.
- [ ] Contrassegnare due video e selezionarne un terzo. `Delete marked files` deve mostrare due file e la somma delle loro dimensioni. Annullare e verificare che file e contrassegni restino.
- [ ] Filtrare via uno dei contrassegnati. La voce e la conferma contano solo il video contrassegnato visibile. Svuotare il filtro e verificare che tornino entrambi.
- [ ] Confermare su copie locali e su copie su NAS. Verificare il Cestino in locale, l'eliminazione definitiva in rete e la permanenza dei contrassegni dei file che non si possono eliminare.
- [ ] Verificare [le prove 1.16.0](TEST-PLAN-1.16.0.md) ancora aperte e [la regressione generale](TEST-REGRESSION.md).
