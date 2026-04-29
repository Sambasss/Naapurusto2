namespace NaapurustoSovellus
{
    public class LemAsukas : Asukas
    {
        public string Lemmikki { get; set; }

        public LemAsukas() { }

        public LemAsukas(string nimi, int kodinNumero, string lemmikki)
            : base(nimi, kodinNumero)
        {
            Lemmikki = lemmikki;
        }

        public override void TulostaTiedot()
        {
            Console.WriteLine($"Asukas: {Nimi}, Osoite: {KodinNumero}, Lemmikki: {Lemmikki}");
        }
    }
}
