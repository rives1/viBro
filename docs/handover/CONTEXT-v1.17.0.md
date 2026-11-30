# viBro 1.17.0

Versione in prova dal 30 novembre 2026. L'ultima release confermata è la 1.15.0. Sono incluse anche le modifiche della 1.16.0 al menu in fullscreen e al formato nelle gallerie.

- Il clic centrale passa per l'hook nativo del video in `MainWindow.VideoMouse.cs`. Contrassegna quello caricato e usa il normale avanzamento dell'elenco. Il clic su uno già contrassegnato toglie il segno senza avanzare.
- I contrassegni sono in memoria, per percorso, e diventano uno stato della riga `VideoItem`. Restano dopo F5 e dopo aver cambiato cartella, fino alla chiusura del programma.
- Il comando `Delete marked files` condivide l'operazione di eliminazione già presente in `MainWindow.FileOps.cs`. Usa le righe visibili della cartella corrente e chiede sempre conferma con quantità, dimensione totale e destinazione.
- La versione si imposta in `Directory.Build.props`. L'EXE portabile si genera con `build.cmd`. La build è stata verificata su Windows x64. Le prove interattive sono nel [piano 1.17.0](../TEST-PLAN-1.17.0.md).

Per riprendere il lavoro, leggere anche [CONTEXT.md](../../CONTEXT.md) e [SPEC.md](../../SPEC.md).
