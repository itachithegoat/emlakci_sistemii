using System.Text.Json;

namespace emlakci_sistemi
{
    public static class Baza
    {
        public static List<Ev> evler = new List<Ev>();
        public static List<Satis> satislar = new List<Satis>();
        private static readonly string evFayli = Path.Combine(AppContext.BaseDirectory, "evler.json");
        private static readonly string satisFayli = Path.Combine(AppContext.BaseDirectory, "satislar.json");

        public static void Yukle()
        {
            if (File.Exists(evFayli))
            {
                string evMetni = File.ReadAllText(evFayli);
                evler = JsonSerializer.Deserialize<List<Ev>>(evMetni) ?? new List<Ev>();
            }
            else
            {
                NumuneElaveEt();
            }

            if (File.Exists(satisFayli))
            {
                string satisMetni = File.ReadAllText(satisFayli);
                satislar = JsonSerializer.Deserialize<List<Satis>>(satisMetni) ?? new List<Satis>();
            }
            else
            {
                satislar = new List<Satis>();
            }

            Saxla();
        }

        public static void Saxla()
        {
            JsonSerializerOptions secim = new JsonSerializerOptions { WriteIndented = true };
            File.WriteAllText(evFayli, JsonSerializer.Serialize(evler, secim));
            File.WriteAllText(satisFayli, JsonSerializer.Serialize(satislar, secim));
        }

        private static void NumuneElaveEt()
        {
            evler = new List<Ev>
            {
                new Ev { Id = 1, Unvan = "Nizami küçəsi 45", Rayon = "Səbail", OtaqSayi = 3, Sahe = 110, Qiymet = 245000, SahibAdi = "Aysel Məmmədova", Telefon = "050 111 22 33" },
                new Ev { Id = 2, Unvan = "Xətai prospekti 18", Rayon = "Xətai", OtaqSayi = 2, Sahe = 78, Qiymet = 158000, SahibAdi = "Elvin Əliyev", Telefon = "050 222 33 44" },
                new Ev { Id = 3, Unvan = "Gənclik küçəsi 9", Rayon = "Nərimanov", OtaqSayi = 4, Sahe = 145, Qiymet = 320000, SahibAdi = "Nigar Həsənova", Telefon = "050 333 44 55" },
                new Ev { Id = 4, Unvan = "Əhmədli qəsəbəsi 27", Rayon = "Yasamal", OtaqSayi = 3, Sahe = 96, Qiymet = 132000, SahibAdi = "Murad Quliyev", Telefon = "050 444 55 66" },
                new Ev { Id = 5, Unvan = "İstiqlaliyyət küçəsi 12", Rayon = "Suraxanı", OtaqSayi = 5, Sahe = 190, Qiymet = 540000, SahibAdi = "Leyla Rzayeva", Telefon = "050 555 66 77" },
                new Ev { Id = 6, Unvan = "Binəqədi şossesi 31", Rayon = "Binəqədi", OtaqSayi = 2, Sahe = 72, Qiymet = 98000, SahibAdi = "Orxan Cəfərov", Telefon = "050 666 77 88" },
                new Ev { Id = 7, Unvan = "Neftçilər prospekti 6", Rayon = "Nizami", OtaqSayi = 3, Sahe = 105, Qiymet = 189000, SahibAdi = "Günel İsmayılova", Telefon = "050 777 88 99" },
                new Ev { Id = 8, Unvan = "Mərdəkan yolu 14", Rayon = "Xəzər", OtaqSayi = 4, Sahe = 160, Qiymet = 275000, SahibAdi = "Rəşad Abbasov", Telefon = "050 888 99 00" }
            };
        }
    }
}
