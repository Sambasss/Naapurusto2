using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace NaapurustoSovellus
{
    public class Naapurusto
    {
        private List<ITulostettava> _oliot = new();

        private JsonSerializerOptions _asetukset = new()
        {
            WriteIndented = true,
            TypeInfoResolver = new DefaultJsonTypeInfoResolver
            {
                Modifiers =
                {
                    (typeInfo) =>
                    {
                        if (typeInfo.Type == typeof(ITulostettava))
                        {
                            typeInfo.PolymorphismOptions = new JsonPolymorphismOptions
                            {
                                TypeDiscriminatorPropertyName = "$type",
                                IgnoreUnrecognizedTypeDiscriminators = true,
                                DerivedTypes =
                                {
                                    new JsonDerivedType(typeof(Asukas), "henkilo"),
                                    new JsonDerivedType(typeof(LemAsukas), "asukas"),
                                    new JsonDerivedType(typeof(Yritys), "yritys")
                                }
                            };
                        }
                    }
                }
            }
        };

        public void Lisaa(ITulostettava olio)
        {
            _oliot.Add(olio);
        }

        public void Poista(string tunniste)
        {
            var poistettava = _oliot.Find(o => o.GetTunniste() == tunniste);
            if (poistettava != null)
            {
                _oliot.Remove(poistettava);
                Console.WriteLine("Poistettu.");
            }
            else
            {
                Console.WriteLine("Ei löytynyt.");
            }
        }

        public void TulostaKaikki()
        {
            if (_oliot.Count == 0)
            {
                Console.WriteLine("Ei kohteita.");
                return;
            }

            foreach (var o in _oliot)
            {
                o.TulostaTiedot();
            }
        }

        public void Tallenna(string polku)
        {
            var json = JsonSerializer.Serialize(_oliot, _asetukset);
            File.WriteAllText(polku, json);
        }

        public void Lataa(string polku)
        {
            if (!File.Exists(polku)) return;

            var json = File.ReadAllText(polku);
            _oliot = JsonSerializer.Deserialize<List<ITulostettava>>(json, _asetukset)
                      ?? new List<ITulostettava>();
        }
    }
}
