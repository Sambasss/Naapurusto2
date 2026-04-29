namespace NaapurustoSovellus
{
    public class Yritys : ITulostettava
    {
        public string YrityksenNimi { get; set; }

        public Yritys() { }

        public Yritys(string nimi)
        {
            YrityksenNimi = nimi;
        }

        public void TulostaTiedot()
        {
            Console.WriteLine($"Yritys: {YrityksenNimi}");
        }

        public string GetTunniste() => YrityksenNimi;
    }
}
