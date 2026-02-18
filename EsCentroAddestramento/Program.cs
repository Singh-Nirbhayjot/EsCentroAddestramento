using System;
using static System.Console;

enum TipoMostro
{
    Fuoco,      
    Acqua,     
    Erba,     
    Elettrico,  
    Roccia      
}

enum LivelloEnergia
{
    Basso, 
    Medio,  
    Alto    
}

struct MostroDigitale
{
    public int codice;
    public TipoMostro tipo;
    public LivelloEnergia energia;
    public int eta;
    public int forza;
    public string allenatore;

    public MostroDigitale(int c, TipoMostro t, LivelloEnergia e, int et, int f, string a)
    {
        codice = c;
        tipo = t;
        energia = e;
        eta = et;
        forza = f;
        allenatore = a;
    }

    // restituisce true se livello energia non è basso
    public bool EAllenabile()
    {
        return energia != LivelloEnergia.Basso;
    }

    // cambia nome dell'allenatore
    public void CambiaAllenatore(string nuovoAllenatore)
    {
        allenatore = nuovoAllenatore;
    }

    // aumenta la forza senza superare 100
    public void Allena(int punti)
    {
        forza = forza + punti;
        if (forza > 100)
            forza = 100;
    }

    // restituisce una stringa con tutte le info
    public string Stampa()
    {
        return $"Codice: {codice} - Tipo: {tipo} - Energia: {energia} - Eta: {eta} - Forza: {forza} - Allenatore: {allenatore}";
    }

    // restituisce true se l'energia e' Basso
    public bool EStanco()
    {
        return energia == LivelloEnergia.Basso;
    }
}

class Program
{
    // true dopo aver inizializzato il centro almeno una volta
    static bool inizializzato = false;

    static void Main(string[] args)
    {
        MostroDigitale[] centro = new MostroDigitale[5];
        string scelta;

        do
        {
            WriteLine("\n===== CENTRO ADDESTRAMENTO MOSTRI DIGITALI =====");
            WriteLine("1. Inizializza centro");
            WriteLine("2. Allena un mostro (per codice)");
            WriteLine("3. Cambia allenatore a un mostro (per codice)");
            WriteLine("4. Scambia allenatori tra due mostri");
            WriteLine("5. Visualizza tutti i mostri");
            WriteLine("6. Filtra per tipo di mostro");
            WriteLine("7. Filtra per livello di energia");
            WriteLine("8. Visualizza mostri stanchi");
            WriteLine("e. Esci");

            do
            {
                WriteLine("Scegli una funzione:");
                scelta = ReadLine();
            } while (scelta != "1" && scelta != "2" && scelta != "3" &&
                     scelta != "4" && scelta != "5" && scelta != "6" &&
                     scelta != "7" && scelta != "8" && scelta != "e");

            switch (scelta)
            {
                case "1":
                    InizializzaCentro(centro);
                    break;
                case "2":
                    if (!inizializzato) WriteLine("Prima inizializza il centro!");
                    else AllenaMostro(centro);
                    break;
                case "3":
                    if (!inizializzato) WriteLine("Prima inizializza il centro!");
                    else CambiaAllenatore(centro);
                    break;
                case "4":
                    if (!inizializzato) WriteLine("Prima inizializza il centro!");
                    else ScambiaAllenatori(centro);
                    break;
                case "5":
                    if (!inizializzato) WriteLine("Prima inizializza il centro!");
                    else VisualizzaTutti(centro);
                    break;
                case "6":
                    if (!inizializzato) WriteLine("Prima inizializza il centro!");
                    else FiltraPerTipo(centro);
                    break;
                case "7":
                    if (!inizializzato) WriteLine("Prima inizializza il centro!");
                    else FiltraPerEnergia(centro);
                    break;
                case "8":
                    if (!inizializzato) WriteLine("Prima inizializza il centro!");
                    else VisualizzaStanchi(centro);
                    break;
                case "e":
                    WriteLine("Arrivederci da Bitlandia!");
                    break;
            }

        } while (scelta != "e");
    }
    //Controllo codice che può essere solo 1
    // centro: l'array dove cercare
    // cod: il codice da controllare
    // quanti: fino a quale posizione controllare
    // escludi: quale posizione saltare (-1 = non saltare nessuna)
    static bool CodiceDoppio(MostroDigitale[] centro, int cod, int quanti, int escludi)
    {
        for (int i = 0; i < quanti; i++)
        {
            if (i != escludi && centro[i].codice == cod)
                return true;
        }
        return false;
    }

    //   CERCA PER CODICE
    // ritorna la posizione se trova il codice, -1 se non lo trova
    static int CercaCodice(MostroDigitale[] centro, int cod)
    {
        for (int i = 0; i < centro.Length; i++)
        {
            if (centro[i].codice == cod)
                return i;
        }
        return -1;
    }

    //  INIZIALIZZA CENTRO
    static void InizializzaCentro(MostroDigitale[] centro)
    {
        for (int i = 0; i < centro.Length; i++)
        {
            WriteLine("\nMostro n: " + (i + 1));

            int codice;
            do
            {
                do
                {
                    WriteLine("Inserisci codice:");
                } while (!int.TryParse(ReadLine(), out codice));

                if (CodiceDoppio(centro, codice, i, -1))
                    WriteLine("Codice gia esistente. Riprova.");

            } while (CodiceDoppio(centro, codice, i, -1));

            int sceltaTipo;
            do
            {
                WriteLine("Tipo (0=Fuoco, 1=Acqua, 2=Erba, 3=Elettrico, 4=Roccia):");
            } while (!int.TryParse(ReadLine(), out sceltaTipo) || sceltaTipo < 0 || sceltaTipo > 4);
            TipoMostro tipo = (TipoMostro)sceltaTipo;

            int sceltaEnergia;
            do
            {
                WriteLine("Energia (0=Basso, 1=Medio, 2=Alto):");
            } while (!int.TryParse(ReadLine(), out sceltaEnergia) || sceltaEnergia < 0 || sceltaEnergia > 2);
            LivelloEnergia energia = (LivelloEnergia)sceltaEnergia;

            int eta;
            do
            {
                WriteLine("Inserisci eta (> 0):");
            } while (!int.TryParse(ReadLine(), out eta) || eta <= 0);

            int forza;
            do
            {
                WriteLine("Inserisci forza (1-100):");
            } while (!int.TryParse(ReadLine(), out forza) || forza < 1 || forza > 100);

            Write("Allenatore: ");
            string allenatore = ReadLine();

            // creo il mostro col costruttore
            centro[i] = new MostroDigitale(codice, tipo, energia, eta, forza, allenatore);
        }

        inizializzato = true;
        WriteLine("Centro inizializzato");
    }

    //  ALLENA UN MOSTRO
    static void AllenaMostro(MostroDigitale[] centro)
    {
        int cod;
        do
        {
            WriteLine("Codice del mostro da allenare:");
        } while (!int.TryParse(ReadLine(), out cod));

        int posizione = CercaCodice(centro, cod);
        if (posizione == -1)
        {
            WriteLine("Mostro non trovato");
            return;
        }

        // controllo se e' allenabile usando il metodo 
        if (!centro[posizione].EAllenabile())
        {
            WriteLine("Questo mostro ha energia Bassa, non puo essere allenato");
            return;
        }

        // chiedo punti aggiungere
        int punti;
        do
        {
            WriteLine("Quanti punti di forza vuoi aggiungere (1-100):");
        } while (!int.TryParse(ReadLine(), out punti) || punti < 1 || punti > 100);

        // uso il metodo Allena 
        centro[posizione].Allena(punti);

        WriteLine("Allenamento completato");
        WriteLine(centro[posizione].Stampa());
    }

    //  CAMBIA ALLENATORE
    static void CambiaAllenatore(MostroDigitale[] centro)
    {
        int cod;
        do
        {
            WriteLine("Codice del mostro:");
        } while (!int.TryParse(ReadLine(), out cod));

        int posizione = CercaCodice(centro, cod);
        if (posizione == -1)
        {
            WriteLine("Mostro non trovato!");
            return;
        }

        WriteLine("Mostro trovato:");
        WriteLine(centro[posizione].Stampa());

        Write("Nuovo allenatore: ");
        string nuovoAllenatore = ReadLine();

        // uso il metodo CambiaAllenatore 
        centro[posizione].CambiaAllenatore(nuovoAllenatore);

        WriteLine("Allenatore cambiato!");
        WriteLine(centro[posizione].Stampa());
    }

    //   SCAMBIA ALLENATORI
    static void ScambiaAllenatori(MostroDigitale[] centro)
    {
        int cod1;
        do
        {
            WriteLine("Codice primo mostro:");
        } while (!int.TryParse(ReadLine(), out cod1));

        int posizione1 = CercaCodice(centro, cod1);
        if (posizione1 == -1)
        {
            WriteLine("Primo mostro non trovato!");
            return;
        }

        int cod2;
        do
        {
            WriteLine("Codice secondo mostro:");
        } while (!int.TryParse(ReadLine(), out cod2));

        int posizione2 = CercaCodice(centro, cod2);
        if (posizione2 == -1)
        {
            WriteLine("Secondo mostro non trovato!");
            return;
        }

        string temp = centro[posizione1].allenatore;
        centro[posizione1].CambiaAllenatore(centro[posizione2].allenatore);
        centro[posizione2].CambiaAllenatore(temp);

        WriteLine("Allenatori scambiati!");
    }

    //  VISUALIZZA TUTTI
    static void VisualizzaTutti(MostroDigitale[] centro)
    {
        WriteLine("\n=== CENTRO DI BITLANDIA ===");
        for (int i = 0; i < centro.Length; i++)
        {
            WriteLine(centro[i].Stampa());
        }
    }

    //  FILTRA PER TIPO
    static void FiltraPerTipo(MostroDigitale[] centro)
    {
        int sceltaTipo;
        do
        {
            WriteLine("Tipo (0=Fuoco, 1=Acqua, 2=Erba, 3=Elettrico, 4=Roccia):");
        } while (!int.TryParse(ReadLine(), out sceltaTipo) || sceltaTipo < 0 || sceltaTipo > 4);

        TipoMostro tipo = (TipoMostro)sceltaTipo;
        bool trovato = false;

        for (int i = 0; i < centro.Length; i++)
        {
            if (centro[i].tipo == tipo)
            {
                WriteLine(centro[i].Stampa());
                trovato = true;
            }
        }

        if (!trovato)
            WriteLine("Nessun mostro di quel tipo.");
    }

    //   FILTRA PER ENERGIA
    static void FiltraPerEnergia(MostroDigitale[] centro)
    {
        int sceltaEnergia;
        do
        {
            WriteLine("Energia (0=Basso, 1=Medio, 2=Alto):");
        } while (!int.TryParse(ReadLine(), out sceltaEnergia) || sceltaEnergia < 0 || sceltaEnergia > 2);

        LivelloEnergia energia = (LivelloEnergia)sceltaEnergia;
        bool trovato = false;

        for (int i = 0; i < centro.Length; i++)
        {
            if (centro[i].energia == energia)
            {
                WriteLine(centro[i].Stampa());
                trovato = true;
            }
        }

        if (!trovato)
            WriteLine("Nessun mostro con quel livello di energia.");
    }

    //   VISUALIZZA STANCHI 
    static void VisualizzaStanchi(MostroDigitale[] centro)
    {
        WriteLine("\n=== MOSTRI STANCHI ===");
        bool trovato = false;

        for (int i = 0; i < centro.Length; i++)
        {
            // uso il metodo EStanco 
            if (centro[i].EStanco())
            {
                WriteLine(centro[i].Stampa());
                trovato = true;
            }
        }

        if (!trovato)
            WriteLine("Nessun mostro stanco. Tutti carichi");
    }
}