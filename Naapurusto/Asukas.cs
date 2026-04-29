namespace NaapurustoSovellus
{
    public class Asukas : ITulostettava
    {
        public string Nimi { get; set; }
        public int KodinNumero { get; set; }

        public Asukas() { }

        public Asukas(string nimi, int kodinNumero)
        {
            Nimi = nimi;
            KodinNumero = kodinNumero;
        }

        public virtual void TulostaTiedot()
        {
            Console.WriteLine($"Henkilö: {Nimi}, Osoite: {KodinNumero}");
        }

        public virtual string GetTunniste() => Nimi;
    }
}
