namespace es_19._30
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> voti = new List<int>();
            string input;
            int voto;
            do
            {
                Console.Write("Inserisci un voto (invio per terminare): ");
                input = Console.ReadLine();
                if (int.TryParse(input, out voto) && voto > 1 && voto < 11)
                {
                    voti.Add(voto);
                }
                else if (input != "")
                {
                    Console.WriteLine("Voto non valido. Inserisci un numero tra 2 e 10.");
                }
            } while (input != "");
            int massimo = voti.Max();
            int numeroMassimi = 0;
            foreach (int v in voti)
            {
                if (v == massimo)
                {
                    numeroMassimi++;
                }
            }
            Console.WriteLine($"Il voto massimo è {massimo} ed è stato ottenuto in {numeroMassimi} materie");
            float media = (float)voti.Average();
            Console.WriteLine($"La media dei voti è {media}");
            int crediti = 0;
            switch (media)
            {
                case 6:
                    crediti = 7;
                    break;
                case <= 7 and > 6:
                    crediti = 8;
                    break;
                case <= 8 and > 7:
                    crediti = 9;
                    break;
                case <= 9 and > 8:
                    crediti = 10;
                    break;
                case <= 10 and > 9:
                    crediti = 11;
                    break;
            }
            Console.WriteLine($"I crediti ottenuti sono {crediti}");
            voti.Sort();
            Console.WriteLine("Voti in ordine crescente:");
            foreach (int v in voti)
            {
                Console.WriteLine(v);
            }
        }
    }
}
