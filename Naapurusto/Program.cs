namespace NaapurustoSovellus
{

    class Program
    {
        static void Main()
        {
            string tiedosto = "naapurusto.json";
            Naapurusto naapurusto = new();

            naapurusto.Lataa(tiedosto);

            while (true)
            {
                Console.WriteLine("\n1 = Lisää asukas");
                Console.WriteLine("2 = Lisää lemmikillinen asukas");
                Console.WriteLine("3 = Lisää yritys");
                Console.WriteLine("4 = Näytä kaikki");
                Console.WriteLine("5 = Poista");
                Console.WriteLine("0 = Lopeta");
                Console.Write("Valinta: ");

                string valinta = Console.ReadLine();

                switch (valinta)
                {
                    case "1":
                        Console.Write("Nimi: ");
                        string nimi = Console.ReadLine();

                        Console.Write("Kodin numero: ");
                        int numero = int.Parse(Console.ReadLine());

                        naapurusto.Lisaa(new Asukas(nimi, numero));
                        break;

                    case "2":
                        Console.Write("Nimi: ");
                        nimi = Console.ReadLine();

                        Console.Write("Kodin numero: ");
                        numero = int.Parse(Console.ReadLine());

                        Console.Write("Lemmikki: ");
                        string lemmikki = Console.ReadLine();

                        naapurusto.Lisaa(new LemAsukas(nimi, numero, lemmikki));
                        break;

                    case "3":
                        Console.Write("Yrityksen nimi: ");
                        string ynimi = Console.ReadLine();

                        naapurusto.Lisaa(new Yritys(ynimi));
                        break;

                    case "4":
                        naapurusto.TulostaKaikki();
                        break;

                    case "5":
                        Console.Write("Anna nimi poistettavalle: ");
                        string poistettava = Console.ReadLine();
                        naapurusto.Poista(poistettava);
                        break;

                    case "0":
                        naapurusto.Tallenna(tiedosto);
                        return;

                    default:
                        Console.WriteLine("Virheellinen valinta.");
                        break;
                }
            }
        }
    }
}
