# v.0.4.0
- spostare la barra di scorrimento in alto
- a full screen visualizzare la barra si scorrimento centrata e in alto, larga circa il 40% della larghezza dello schermo
- creare un icona per l'applicazione

# v.0.4.1
- creare icone anche per i nodi sull albero delle cartelle e i dischi in modo da essere graficamente piu accattivante
- quando clicco sulla barra di scorrmento per la posizione della riproduzione video se tengo premuto il tasto del mouse l'indicatore dov
rebbe seguire lo spostamento del mouse stesso. ora invece devo cliccare un'altra volta per farlo
- l'altezza delle righe nella lista dei nomi dei file dovrebbe essere piu bassa. 

# v.0.5.0
- doppio click sulla finestra video va in fullscreen. se doppio click in fullscreen si torna a finestra normale
- tasto destro sulla finestra video apre menu con delete e spostamento (come con il tasto W)
- in fullscreen la rotella del mouse avanza al prossimo video oppure torna al precedente video
- singolo click sull'area del video start/stop sia in finestra che in fullscreen

# v.0.6.0
- anche in modalita finestra la rotella del mouse avanza al prossimo video o torna indietro al precedente video
- la barra di stato sul fondo deve essere piu bassa alta poco piu delle lettere che contiene
- nella barra di stato indicare quanti file sono presenti nella cartella selezizonata e los pazioni totale di tutti i file della stessa cartella
- sulla finestra video se premo il tasto destro e tenog premuto e mi muovo a destra o sinistra deve avvenire lo spostamento del time del video
- la rotella sula barra del timetracking sposta ad ogni scato di 3 secondi
- lo stato play/stop del video deve rimanere tale anche quando cambio selezione del file. esempio: se il file è in riproduzione e, con tasti o rotella mi sposto su un altro file su quest'ultimo la riproduzione deve partire
- aggiungi nel menu del tasto destro sul video anche la possibilità di copiare il file con le stesse modalità dello spostamento
- a schermo intero sposta la barra del time tracking sul fondo
- la box di conferma della cancellazione dovrebbe aprirsi vicino alla posizione in cui è stato richiamato il menu tasto destro sul video
- CTRL+W chiude l'applicazione

# v.1.0.0
ripulitura e generazione 

# v.1.1.0
- metti un icona delle cartelle anche prima del campo in cui è possibile inserire manualmente il percorso delle cartelle
- nella maschera di rinomina del file posizionati con il cursore all'inizio del nome
- cambio di funzione. in modalità finestra la rotella funziona come spostamento time del video. in modalità fullscreen continua come ora spostandosi fra i file
- in modalità finestra sposta nuovamente la barra del time e del volume sopra la Lista file e sotto alla finestra video

# v.1.2.0
- Icone al posto delle scritte su Play/Pause, Mute, Browse e Theme, usando il font di icone di Windows 11 (Segoe Fluent Icons). Il tooltip mostra anche il tasto corrispondente - Barra più compatta e moderna; l’icona di Mute indica lo stato
- Tempo sotto il puntatore quando il mouse passa sulla barra temporale (es. “00:42:17”), senza anteprima dell’immagine - Clic precisi prima di cliccare
- Indicazione del file in riproduzione nell’elenco (icona ▶ o testo in grassetto), distinta dalla selezione - Con la riproduzione conservata al cambio file (0.6.0) si capisce subito cosa sta suonando
- Posizione nella cartella nella barra di stato: “12 / 128 videos · 412.5 GB” - Orientamento quando si scorre con D/E o la rotella
- Tempo sovrapposto al video (OSD di mpv) per ~1 s dopo un salto con tasti, rotella o trascinamento, utile soprattutto a schermo intero - Si vede dove si è arrivati anche senza la fascia
- Riquadro dei comandi con CTRL+F2: le scorciatoie di tastiera e mouse in una finestra - Le funzioni del mouse (rotella, trascinamento col tasto destro) oggi si scoprono solo dal README
- al cambio di file in full screen mostrare il nome del file caricato per 0,80 secondi

# v.1.3.0
- se premo SHIFT+ENTER lancio l'applicazione di windows che apre nativamente il file
- nella lista mostra anche le sottocartelle presenti nella cartella selezionata
- cambio di funzionalità: sia in fullscreen che modalita finestra se il mouse si trova sulla barra di scorrimento del tempo del video la rotella deve spostarsi fra i video. rotella giu prossimo video rotella su video precedente, quando il mouse è sulla finestra del video la rotella scorre il tempo del video

# v.1.4.0
- spostare nel file .ini tutti i parametri di durate espresse in secondi degi salti temporali. secondo questi 3 ordini di grandezza:
    piccolo: es. freccia destra/sinistra oppure rotella del mouse
    medio: pgup/pgdown
    grande: alt+pgup/alt+pgdown
- inserire nel file .ini un paraemtro per generare o meno il file "viBro-metrics.csv"

# v.1.5.0
- selezionare una pezzo del video. premere "I" per il marke iniziale e "O" per il marker finale e poi con F9 generare un file che contiene solo la parte selezionata. rinominare questo file aggiungendo alla fine del nome "-extract-" e poi data ora e minuto. Esempio: nomefile.mp4 -> nomefile-extract261103-1445.mp4
il file viene salvato nella stessa cartella del file selezionato

# v.1.6.0
- con la pressione del tasto F10 creare una galleria dei video nella cartella aprendo una finestra separata che mostri per ogni video una riga con 5 immagini prese all'interno del video stesso negli stessi intervalli di tempo. Esempioun fotogramma al minuto 1.00, 2:00, 3:00, 4:00  e l'ultimo fotogramma un minuto prima della fine del video.
selezionando la riga il programma si posiziona sullo stesso file nella finestra dei nomi dei file.

# v.1.7.0
- nella lista file deve essere possibile selezionare piu di 1 file alla volta secondo la normale selezione di windows, con il tasto CTRL oppure un range con il tasto SHIFT. su questa selezione agiranno i comandi di copia, cancellazione e spsotamento dei file. quando piu` di un file e` selezionato la finestra video carica l' ultimo file selezionato

# v.1.8.0
- F5 aggiorna il contenuto sia della lista cartelle che della lista file
- mostra anche i file .avi nella lista file e permetti la loro visualizzaione e gestione
- quando lancio la cancellazione cliccando sulla finestra del video e selezionando l' opzione dal menu non richiedere la conferma 
- anche nella galleria il tasto destro del mouse deve permettere le stesse operazioni di qquando clicco. sempre con il tasto destro, nella finestra video

# v.1.9.0
- la rotella sul video dovrebbe funzionare anche quando la finestra non è in primo piano
- quando si gira la rotella posizionati sulla timeline del  video inverti il senso di funzionamento per lo spostamento fra i file
- quando sono sulla finestra del video se tengo premuto il tasto destro del mouse e la rotella, sposto la selezione fra i file video come quando uso la rotella sulla timeline del video. al rilascio del tasto destro del mouse il menu tasto destro non deve apparire
- la lista file deve mostrare anche i file con estenzione, .mov e .m4v

# v.1.10.0
- aggiungi al file .ini le impostazioni per le mappature dei tasti funzione

# v.1.11.0
- nella lista file quando seleziono alcuni file e premo F12 si apre una finestra come quella della galleria con 10 fotogrammi di tutti i file selezionati (uno ogni 10% del tempo del file e l'ultimo al 99% della durata del video, questo parametro deve essere inserito nel file .ini). gli spazi fra le strisce orizzonali che contengono il blocco dei fotogrammi devono essere ridotti al minimo, non serve indicare il timestamp dei fotogrammi. Le funzioni sui file sono le stesse della galleria.

# v.1.12.0
rifiniture varie suggerite da claude
- viBro-metrics.csv è attivo per impostazione predefinita. A ogni salto e caricamento il file viene aperto due volte, sul thread dell’interfaccia, e non ha limite di dimensione. Serviva nella fase di misura, ora non più.	Predefinito false, oppure un limite di dimensione come per il log degli errori. Nel tuo viBro.ini c’è già scritto true: andrebbe cambiato a mano.	Medio
- Nelle gallerie (F10, F12) la tastiera non funziona, a parte Esc: per eliminare o spostare serve il tasto destro.	Far valere anche lì i tasti di [Keys] per elimina, sposta, copia, Play/Pause.	Medio
- Durante un’eliminazione di più file la finestra resta utilizzabile, e così nei primi 0,4 s di uno spostamento. Un clic su un file coinvolto lo carica e fa fallire l’operazione su quel file. Nessuna perdita di dati, solo un errore evitabile.	Non caricare i file coinvolti finché l’operazione è in corso.	Basso
- .gitignore non esclude *.avi e *.m4v, aggiunti nella 1.8.0 e 1.9.0. Un video di prova nella cartella potrebbe finire nel repository pubblico.	Aggiungere le due estensioni.	Basso, ma immediato
- Galleria F12: 11 avvii di ffmpeg per video (uno per la durata, dieci per le immagini).	Un solo avvio per video. Il guadagno non lo conosco: va misurato sul NAS prima di decidere.	Da misurare
- Piani di prova: 16 file, con la regressione riscritta ogni volta e sempre più lunga.	Un’unica lista di regressione, più un piano breve per le novità di ogni versione.	Basso



# v.1.13.0
- I messaggi si sovrascrivono. La barra di stato ha un solo testo, aggiornato da 51 punti del codice: un errore (“file non spostato”) sparisce al primo caricamento successivo.	Messaggi importanti (errori, esito delle operazioni) colorati e fermi qualche secondo; un clic sulla barra apre l’elenco degli ultimi 20 messaggi.	Medio
- A schermo intero il cursore resta sopra il video.	Cursore nascosto dopo 2 s di immobilità, insieme alla fascia. Era già tra le proposte non scelte.	Basso
- Nelle gallerie non si vede quale video è caricato.	Bordo colorato sulla riga del video caricato, che segue anche D/E.	Basso
- Il volume si regola solo col mouse e non ha indicazione a schermo intero.	Comandi VolumeUp / VolumeDown in [Keys] (es. + / -), con il valore mostrato sopra il video come già il tempo.	Basso
- Riquadro video nero e vuoto finché non scegli un file.	Al centro un testo leggero: “Select a video · F10 gallery · Ctrl+F2 commands”. Utile anche per scoprire i comandi.	Basso
- Le gallerie si riaprono sempre a 1200×800 al centro dello schermo.	Ricordare posizione e dimensione nel file .ini, separate per F10 e F12. Su due monitor fa molta differenza.	Basso
- Barra del percorso solo testuale.	Percorso “a briciole” cliccabile, con Backspace per la cartella superiore. Era già proposta.	Medio
- La barra di stato in basso è sovraccarica: riepilogo della cartella, nome del file (già in grassetto nell’elenco), codec e risoluzione, hwdec: d3d11va, switch 59 ms, mem 372 MB. Gli ultimi tre sono dati di diagnostica di quando misuravamo le prestazioni; per l’uso quotidiano sono rumore, e i messaggi importanti si perdono in mezzo.	Tre zone fisse: sinistra il riepilogo della cartella; centro i messaggi, con errori in arancio che restano qualche secondo; destra formato e risoluzione (HEVC 1280×720). Tempi, memoria e hwdec solo con MetricsLog=true, oppure nel tooltip.
- Nella galleria non si vede quale video è caricato: nell’elenco è il quarto file, ma la sua riga in galleria è identica alle altre. Anche la riga selezionata non si distingue.	Bordo colorato (il blu degli slider) sulla riga del video caricato, che segue anche D/E e i clic.
- Nella galleria F10 lo spazio tra le righe è largo, circa un quinto dell’altezza della riga, soprattutto per i tempi sotto ogni immagine.	Tempo dentro l’immagine, in basso a destra su una piccola fascia scura, come nei lettori video. Restano solo il nome e lo spazio minimo: circa una riga in più visibile ogni 4–5.
- Due formati per i tempi: 00:00:00 / 00:15:16 sulla barra, 1:20 e 15:02 in galleria.	Un solo formato ovunque, 1:20 o 1:02:15 (senza zeri iniziali inutili), con cifre a larghezza fissa perché il testo non “balli” durante la riproduzione.


# v1.14.0
1. Miglioramento UI: Transizioni di Fading (Smooth UI)
  Obiettivo: Migliorare la percezione di "fluidità" dell'interfaccia senza compromettere la reattività della riproduzione video (che deve rimanere istantanea).

Specifiche Funzionali:
*   Gallerie (F10/F12): L'apertura e la chiusura delle finestre di galleria non devono essere istantanee. Devono presentare un effetto di Fade-In e Fade-Out.
*   Cambio Contenuto Lista: Se una riga dell'elenco viene aggiornata (es. durante lo spostamento file), la transizione deve essere impercettibile.
*   Passaggio Video: Il passaggio tra i video nella galleria deve avere un leggero effetto di "dissolvenza" sulla riga selezionata.

Specifiche Tecniche:
*   Tecnologia: WPF DoubleAnimation su Opacity.
*   Timing: Durata massima di 200ms per l'apertura e 200ms per la chiusura.
*   Logica di esecuzione:
    *   L'animazione deve essere applicata al ContentPresenter o al container della galleria.
    *   Importante: L'animazione della UI non deve bloccare il caricamento del video. Il comando loadfile di libmpv deve partire immediatamente; il video "appare" nel container mentre quest'ultimo esegue il fade.
    *   Utilizzare Storyboard per gestire le transizioni di stato (es. IsVisible $\rightarrow$ Opacity: 0 $\rightarrow$ Opacity: 1).

Success Criteria: L'utente percepisce una transizione "morbida" tra la finestra principale e la galleria; la galleria non "appare" bruscamente sul monitor.


# v.1.15.0
1. Nuova Funzionalità: Smart Filtering (Ricerca Rapida)
Obiettivo: Permettere all'utente di filtrare istantaneamente i contenuti di una cartella contenente molti file (es. >500 video).

Specifiche Funzionali:
*   Barra di Ricerca: Inserire un campo di input testuale sopra l'elenco file (visibile solo se l'elenco contiene più di X elementi, o sempre se attivo).
*   Criteri di Filtro:
    *   Nome: Filtro testuale parziale (case-insensitive).
    *   Estensione: Filtro rapido per tipi di file (es. scrivere ".mp4" mostra solo MP4).
    *   Dimensione: Filtro numerico (es. ">1000" per file > 1GB).
*   Risultati in Tempo Reale: La lista deve aggiornarsi mentre l'utente digita.

Specifiche Tecniche:
*   Data Binding: Utilizzare una CollectionViewSource con un ICollectionView filtrato.
*   Debouncing: Implementare un meccanismo di Debounce di 200ms. Se l'utente scrive velocemente, il filtro non deve essere ricalcolato ad ogni singolo carattere, ma dopo una pausa di 200ms per non bloccare il thread UI.
*   Performance: Il filtro deve agire sugli oggetti VideoItem già caricati in memoria (non deve scatenare nuove scansioni del filesystem).
*   Highlighting: (Opzionale ma consigliato) Evidenziare graficamente la parte di testo corrispondente nel nome del file.

Success Criteria: Digitando "4K" in una cartella con 1000 file, l'elenco si restringe istantaneamente ai soli video con "4K" nel nome.

# v.1.16.0
- quando clicco con il tasto destro nel riquadro del video in fullscreen se il menu` e` troppo lungo ed eccede la dimensione del video si chiude.
- quando apro la galleria vicino al nome del file devi anche indicare il codec e la risoluzione del video


# v.1.17.0
- quando clicco con il tasto centrale del mouse snella finestra video, sia un normale che fullscreen,  devi contrassegnare il file he viene riprodotto come da eliminare, evidenzia la riga nella finestra file in rosso e passa a caricare il file successivo. Se clicco ancora con il tasto centrale del mouse su un file contrassegnato devi togliere il contrassegno. in una voce del menu contestuale del tasto destro aggungi la voce per procedere con l'eliminazione dei file contrassegnati, chiedi conferma prima di procedere indicando quanti sono i file contraasegnati e quanto spazio occupano cumulativamente.
# da valutare

