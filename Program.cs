namespace correzione_verifica
{
    internal class Program
    {
        // funzione esercizio 1
        static bool verifica(string parola)
        {
            for (int i = 0; i < parola.Length; i++)
            {
                for (int j = 0; j < parola.Length; j++)
                {
                    if (i != j)
                    {
                        if (parola[i] == parola[j])
                        {
                            return false;
                        }
                    }
                }
            }
            return true;
        }

        // funzione esercizio 2
        static string genera(string frase)
        {
            string risultato = "";
            frase = frase.Replace(",", "");
            frase = frase.Replace(" ", "");
            for (int i = 0; i < frase.Length; i++)
            {
                if (risultato.Contains(frase[i]) == false)   //controllo se il carattere è già presente nella stringa risultato, se non è presente lo aggiungo
                {
                    risultato += frase[i];
                }
            } 
            return risultato;
        }

        // funzione esercizio 3
        static int[] contaDadi(string lanci)
        {
            int[] risultato = new int[6];
            for (int i = 0; i < lanci.Length; i++)
            {
                int dado = int.Parse(lanci[i].ToString());
                if (dado >= 1 && dado <= 6)
                {
                    risultato[dado - 1]++;
                }
            }
            return risultato;
        }

        static void Main(string[] args)
        {
            // esercizio 1
            string parola = "vangogh";
            verifica(parola);
            if (verifica(parola) == true)
            {
                Console.WriteLine("diverse");
            }
            else
            {
                Console.WriteLine("uguali");
            }

            // esercizio 2
            Console.WriteLine("Correzione verifica esercizio 2");
            string frase = "IO CERCO SEMPRE DI FARE IL MIO MEGLIO, ANCHE SE NON SEMPRE CI RIESCO";
            genera(frase);
            Console.WriteLine(genera(frase));

            // esercizio 3
            string lanci = "11265411243156326123";
            int[] num = new int[6];
            num = contaDadi(lanci);
            for (int i = 0; i < num.Length; i++)
            {
                Console.WriteLine("Il numero " + (i + 1) + " è uscito " + num[i] + " volte");
            }
        }
    }
}
