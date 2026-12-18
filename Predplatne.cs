using System;
using System.Globalization;

namespace StrazcaPredplatnych
{
    // Jedno predplatné, napr. Netflix alebo posilňovňa.
    // Pamätá si názov, cenu, či platím mesačne alebo ročne, kedy budem najbližšie platiť a či ho vôbec používam.
    public class Predplatne
    {
        // Koľko dní pred platbou sa riadok v tabuľke zafarbí na žlto.
        public const int DniNaUpozornenie = 3;

        public string Nazov { get; set; }
        public string Kategoria { get; set; }
        public decimal Cena { get; set; }           // koľko zaplatím naraz
        public bool PlatimRocne { get; set; }       // true = platím raz za rok, false = každý mesiac
        public DateTime DalsiaPlatba { get; set; }  // kedy mi zase stiahnu peniaze
        public bool Pouzivam { get; set; }          // či ho naozaj používam

        // Cena na jeden mesiac. Keď platím ročne, vydelím to 12.
        // Takto viem všetky predplatné porovnať a sčítať.
        public decimal MesacnaCena
        {
            get { return PlatimRocne ? Cena / 12 : Cena; }
        }

        // Cena na celý rok. Keď platím mesačne, vynásobím to 12.
        public decimal RocnaCena
        {
            get { return PlatimRocne ? Cena : Cena * 12; }
        }

        // Text do tabuľky: „mesačne“ alebo „ročne“.
        public string Obdobie
        {
            get { return PlatimRocne ? "ročne" : "mesačne"; }
        }

        // Koľko dní ostáva do platby (0 = platím dnes).
        public int DniDoPlatby
        {
            get { return (DalsiaPlatba.Date - DateTime.Today).Days; }
        }

        // Keď dátum platby už prešiel (napr. som appku dlho nezapol), posúvam ho
        // o mesiac alebo o rok dopredu, kým nie je zase v budúcnosti.
        // Vráti true, ak sa dátum zmenil – vtedy treba zoznam znova uložiť.
        public bool PosunPlatbuDoBuducnosti()
        {
            bool zmenene = false;
            while (DalsiaPlatba.Date < DateTime.Today)
            {
                if (PlatimRocne)
                    DalsiaPlatba = DalsiaPlatba.AddYears(1);
                else
                    DalsiaPlatba = DalsiaPlatba.AddMonths(1);
                zmenene = true;
            }
            return zmenene;
        }

        // Z predplatného spravím jeden riadok textu, ktorý sa uloží do súboru.
        // Napr.: Netflix;Filmy a seriály;12.99;M;2026-12-20;1
        // M = mesačne, R = ročne, 1 = používam, 0 = nepoužívam.
        // Cenu a dátum píšem vždy rovnakým spôsobom, aby sa dali správne načítať späť.
        public string NaRiadokSuboru()
        {
            return Nazov + ";" +
                   Kategoria + ";" +
                   Cena.ToString(CultureInfo.InvariantCulture) + ";" +
                   (PlatimRocne ? "R" : "M") + ";" +
                   DalsiaPlatba.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) + ";" +
                   (Pouzivam ? "1" : "0");
        }

        // Naopak: z riadku zo súboru spravím predplatné.
        // Ak je riadok pokazený (niečo chýba, cena nie je číslo, zlý dátum…), vrátim null
        // a ten riadok sa preskočí, aby program nespadol.
        public static Predplatne ZRiadkuSuboru(string riadok)
        {
            // Riadok rozdelím podľa „;“ – musí mať presne 6 častí.
            string[] casti = riadok.Split(';');
            if (casti.Length != 6) return null;

            // Skontrolujem, či sa dá každá časť prečítať.
            decimal cena;
            DateTime datum;
            bool cenaOk = decimal.TryParse(casti[2], NumberStyles.Number, CultureInfo.InvariantCulture, out cena);
            bool datumOk = DateTime.TryParseExact(casti[4], "yyyy-MM-dd", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out datum);
            bool obdobieOk = casti[3] == "M" || casti[3] == "R";
            bool pouzivamOk = casti[5] == "1" || casti[5] == "0";

            if (!cenaOk || !datumOk || !obdobieOk || !pouzivamOk || cena <= 0 || string.IsNullOrWhiteSpace(casti[0]))
                return null;

            // Všetko je OK, tak z toho spravím predplatné.
            Predplatne p = new Predplatne();
            p.Nazov = casti[0];
            p.Kategoria = casti[1];
            p.Cena = cena;
            p.PlatimRocne = casti[3] == "R";
            p.DalsiaPlatba = datum;
            p.Pouzivam = casti[5] == "1";
            return p;
        }
    }
}
