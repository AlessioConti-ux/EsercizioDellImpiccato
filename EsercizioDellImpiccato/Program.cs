using System.Security.Cryptography;

namespace EsercizioImpiccato
{
    internal class Program
    {
        static int Tent(int difficolta, int tentativi)
        { // Funzione per assegnare in numero di tentativi in basse alla difficolta

            if (difficolta == 1)
            {

                tentativi = 10;

            }
            else if (difficolta == 2)
            {

                tentativi = 7;

            }
            else if (difficolta == 3)
            {
                tentativi = 5;
            }

            return tentativi;
        }//Fine funzione Tent

        static string SceltaParola(int difficolta, int categoria)
        { //serve per scegliere la parola

            string[] animaliF = { "puma", "orca", "lupo", "cane" };
            string[] animaliM = { "cervo", "falco", "bisonte", "zebra" };
            string[] animaliD = { "delfino", "capre", "airone", "scrofa" };

            string[] sportF = { "golf", "judo", "surf", "sci" };
            string[] sportM = { "rugby", "padel", "scherma", "boxe" };
            string[] sportD = { "badminton", "curling", "triunfo", "parkour" };

            string[] cittaF = { "roma", "bari", "napoli", "palermo" };
            string[] cittaM = { "milano", "trestina", "madrid", "londra" };
            string[] cittaD = { "zurigo", "Reykjavik", "zagreb", "oxford" };

            string parola;

            Random rng = new Random();
            int pR = rng.Next(0, 5);

            if (categoria == 1)
            {

                if (difficolta == 1)
                {

                    parola = animaliF[pR];

                }
                else if (difficolta == 2)
                {

                    parola = animaliM[pR];

                }
                else
                {

                    parola = animaliD[pR];

                }
            }
            else if (categoria == 2)
            {

                if (difficolta == 1)
                {

                    parola = sportF[pR];

                }
                else if (difficolta == 2)
                {

                    parola = sportM[pR];

                }
                else
                {

                    parola = sportD[pR];

                }

            }

            else
            {

                if (difficolta == 1)
                {

                    parola = cittaF[pR];

                }
                else if (difficolta == 2)
                {

                    parola = cittaM[pR];

                }
                else
                {

                    parola = cittaD[pR];

                }

            }

            return parola;
        }//fine SceltaParola

        static string ParolaTrasformata(string parola)
        {

            string ParolaSegreta = "";

            for (int i = 0; i < parola.Length; i++)
            {
                ParolaSegreta = ParolaSegreta + "_";
            }

            return ParolaSegreta;

        }

        static void Scelta2(ref string parola, ref string parolaTrasf, ref string lettereUsate, ref bool vittoria, char[] alfabeto, ref string paroleUsate)
        {


            Console.WriteLine("Dimmi la lettera");
            string lettera = Console.ReadLine();

            lettereUsate = lettereUsate + lettera;

            for (int i = 0; i < parola.Length; i++)
            {

                if (parola[i] == lettera[0])
                {//scorre parola e la confronta con lettera


                    char[] parolaTrasfArray = parolaTrasf.ToCharArray();//la trasformo in un array char

                    for (int j = 0; j < parola.Length; j++) //lo scorro e confronto con la lettera
                    {
                        if (parola[i] == lettera[0])//se corrisponde la sostituisco al posto del trattino 
                        {
                            parolaTrasfArray[i] = lettera[0];
                        }
                    }

                    parolaTrasf = new string(parolaTrasfArray);//ritrasformo l array in stringa
                    Console.WriteLine(parolaTrasf);

                }

            }

            for (int i = 0; i < alfabeto.Length; i++)
            {//mi serve per stampare le lettere che l utente ha gia inserito

                if (alfabeto[i] == lettera[0])
                {//scorro l alfabeto fino a quando la lettera non corrisponde

                    char[] paroleUsateArray = paroleUsate.ToCharArray();//creo un array di char con la stringa ParoleUsate
                    paroleUsateArray[i] = lettera[0];//sostituisco il trattino con la lettera 
                    paroleUsate = new string(paroleUsateArray);//la ritrasformo in stringa

                }

            }

            Console.WriteLine("Lettere usate: " + paroleUsate);//stampo le parole Usate

            if (parola == parolaTrasf)
            {//se la parola e stata indovinata finisce il programma
                Console.WriteLine("Complimenti!!! Hai indovinato");
                vittoria = true;
                return;
            }

        }

        static void Scelta3(ref string parola, ref string parolaTrasf)
        {//funzione per gli indizi

            if (parola[0] == parolaTrasf[0])
            {//se la prima lettera e gia stata indovinata non da l indizio
                Console.WriteLine("La prima lettera è già stata indovinata");
                return;
            }
            else
            {
                char[] parolaTrasfArray = parolaTrasf.ToCharArray();//la trasformo in un array char

                for (int j = 0; j < parola.Length; j++) //lo scorro e confronto con la lettera
                {
                    if (parola[0] == parola[j])//se corrisponde la sostituisco al posto del trattino 
                    {
                        parolaTrasfArray[j] = parola[0];
                    }
                }

                parolaTrasf = new string(parolaTrasfArray);//ritrasformo l array in stringa
                Console.WriteLine(parolaTrasf);
            }

        }//fine scelta3

        static void Scelta4(ref string parola, ref string parolaTrasf, ref int contatore)
        {//funzione per il jolly

            if (contatore == 1)
            {
                Console.WriteLine("Hai gia usato il jolly");
                return;
            }

            contatore = contatore + 1;

            Random rng = new Random();
            int indLettera = rng.Next(0, parola.Length); //genero un numero random da 0 alla lunghezza della parola
            char letteraScelta;

            while (parola[indLettera] == parolaTrasf[indLettera])
            {

                indLettera = rng.Next(0, parola.Length); //se la lettera e gia stata trovasta genero un nuovo numero

            }

            letteraScelta = parola[indLettera]; //la lettera scelta e quella che si trova alla posizione del random
            char[] parolaTrasfArray = parolaTrasf.ToCharArray();//la trasformo in un array char

            for (int i = 0; i < parola.Length; i++)
            {

                if (parola[i] == letteraScelta)
                {

                    parolaTrasfArray[i] = letteraScelta;//sostituisco il trattino con la lettera scelta

                }
            }

            parolaTrasf = new string(parolaTrasfArray);//ritrasformo l array in stringa
            Console.WriteLine(parolaTrasf);
        }

        static int Punteggio(ref int punteggio, int tentativi, int difficolta)
        {

            if (difficolta == 1)
            { //difficolta facile 1 punto

                punteggio = punteggio + 1;

                if (tentativi > 7)
                {//do il massimo dei punti
                    punteggio = punteggio + 3;
                }
                else if (tentativi < 7 && tentativi > 4)
                {//do 2 punti
                    punteggio = punteggio + 2;
                }
                else
                {
                    punteggio = punteggio + 1;
                }

            }
            else if (difficolta == 2)
            {//media 2 punti

                punteggio = punteggio + 2;

                if (tentativi > 5)
                {//do il massimo dei punti
                    punteggio = punteggio + 3;
                }
                else if (tentativi < 5 && tentativi > 2)
                {//do 2 punti
                    punteggio = punteggio + 2;
                }
                else
                {
                    punteggio = punteggio + 1;
                }

            }
            else
            {//difficile 3 punti

                punteggio = punteggio + 3;

                if (tentativi > 3)
                {//do il massimo dei punti
                    punteggio = punteggio + 3;
                }
                else
                {
                    punteggio = punteggio + 2;
                }

            }


            return punteggio;
        }

        /// 
        /// MAIN
        /// 
        static void Main(string[] args)
        {
            int contatore = 0;
            int punteggio = 0;
            char[] alfabeto = { 'a', 'b', 'c', 'd', 'e', 'f', 'g', 'h', 'i', 'j', 'k', 'l', 'm', 'n', 'o', 'p', 'q', 'r', 's', 't', 'u', 'v', 'w', 'x', 'y', 'z' };
            string paroleUsate = "";

            for (int i = 0; i < alfabeto.Length; i++)//trasformo parole usate tutto in _
            {
                paroleUsate = paroleUsate + "_";
            }

            string lettereUsate = "";

            Console.WriteLine("=================================");
            Console.WriteLine("|        SCEGLI CATEGORIA       |");
            Console.WriteLine("=================================");
            Console.WriteLine("| 1 | Animali                   |");
            Console.WriteLine("| 2 | Sport                     |");
            Console.WriteLine("| 3 | Città                     |");
            Console.WriteLine("=================================");
            int categoria = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("=================================");
            Console.WriteLine("|     SELEZIONA DIFFICOLTÀ      |");
            Console.WriteLine("=================================)");
            Console.WriteLine("|  1  |  Facile                 |");
            Console.WriteLine("|  2  |  Media                  |");
            Console.WriteLine("|  3  |  Difficile              |");
            Console.WriteLine("=================================");
            int difficolta = Convert.ToInt32(Console.ReadLine());

            int tentativi = 0;
            tentativi = Tent(difficolta, tentativi); //per assegnare il numero di tentativi
            Console.WriteLine("");
            Console.WriteLine("Hai " + tentativi + " tentativi");

            //Genero la parola
            string parola = SceltaParola(difficolta, categoria);

            //la trasformo in trattini
            string parolaTrasf = ParolaTrasformata(parola);
            Console.WriteLine(parola + parolaTrasf);

            while (tentativi > 0)//continua finche ci sono i tentativi
            {

                Console.WriteLine("Ti rimangono " + tentativi);//scala un tentativo per giro
                tentativi = tentativi - 1;

                Console.WriteLine("=========================================");
                Console.WriteLine("|           COSA VUOI FARE?             |");
                Console.WriteLine("=========================================");
                Console.WriteLine("| 1 | Provare ad indovinare la parola   |");
                Console.WriteLine("| 2 | Dire una lettera                  |");
                Console.WriteLine("| 3 | Chiedere un indizio(prima lettera)|");
                Console.WriteLine("| 4 | Usare la lettera jolly            |");
                Console.WriteLine("=========================================");

                int scelta1 = Convert.ToInt32(Console.ReadLine());

                if (scelta1 == 1)
                { //prova ad indovinare la parola

                    Console.WriteLine("Dimmi la parola");
                    string indovinata = Console.ReadLine();
                    if (indovinata == parola)
                    {
                        Console.WriteLine("Complimenti hai indovinato");
                        Console.WriteLine("Il tuo punteggio è " + Punteggio(ref punteggio, tentativi, difficolta));
                        return;
                    }
                    else
                    {

                        Console.WriteLine("Non hai indovinato, mi dispiace");

                    }

                }//fine scelta 1

                else if (scelta1 == 2)
                {//Dice una lettera

                    bool vittoria = false;
                    Scelta2(ref parola, ref parolaTrasf, ref lettereUsate, ref vittoria, alfabeto, ref paroleUsate);

                    if (vittoria == true)
                    { //se la parola e giusta finisce il programma
                        Console.WriteLine("Il tuo punteggio e di:  " + Punteggio(ref punteggio, tentativi, difficolta));
                        return;
                    }

                }//fine scelta 2
                else if (scelta1 == 3)
                {//indizio

                    Scelta3(ref parola, ref parolaTrasf);

                }
                else
                { //jolly
                    
                    Scelta4(ref parola, ref parolaTrasf,ref contatore);

                }
            }

            Console.WriteLine("Hai finito i tentativi, la parola era " + parola);
        }
    }
}
