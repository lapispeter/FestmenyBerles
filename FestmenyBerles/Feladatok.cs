using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FestmenyBerles
{
    internal class Feladatok
    {
        private static List<Festmeny> lista = Storage.Beolvasas();

        //2. feladat: Kíválasztott hónapban mennyi volt a teljes bevétel?
        public static void Feladat2()
        {
            int ho = BekerSzam(1, 12);

            int osszeg = 0;

            foreach (Festmeny f in lista)
            {
                if (f.Startdate.Month == ho || f.Enddate.Month == ho)
                {
                    osszeg += f.Total_price;
                }
            }

            // Console.Clear();
            Console.WriteLine("2. feladat:");
            Console.WriteLine("A kiválasztott " + ho + ". hónapban: " + osszeg + " volt a teljes bevétel.");

        }
        // Segédfüggvény: szám bekérése min-max között
        // -----------------------
        static int BekerSzam(int min, int max)
        {
            int szam;

            while (true)
            {
                Console.Clear();
                Console.SetCursorPosition(0, 0);
                Console.Write($"Adj meg egy számot a 2. feladathoz {min} és {max} között: ");

                string input = Console.ReadLine();

                if (int.TryParse(input, out szam) && szam >= min && szam <= max)
                {
                    return szam;
                }
            }
        }

        //3. feladat: Mennyi volt a teljes éves bevétel?
        public static void Feladat3()
        {
            int osszeg = 0;

            foreach (Festmeny f in lista)
            {
                osszeg += f.Total_price;

            }
            Console.WriteLine("A teljes éves bevétel: " + osszeg + " Ft");
        }

        //4. feladat: Melyik volt a legdrágább bérlés?
        public static void Feladat4()
        {
            var legdragabb = lista[0];

            foreach (Festmeny f in lista)
            {
                if (f.Total_price > legdragabb.Total_price)
                {
                    legdragabb = f;
                }
            }
            Console.WriteLine("A legdrágább bérlés: " + legdragabb.Title + " (" + legdragabb.Total_price + " Ft)");

        }

        //5. feladat Számolja meg, hány különböző festményt adtak bérbe az év során (a paintingid mező alapján)

        public static void Feladat5()
        {
            var festmenyek = new HashSet<int>();
            foreach (Festmeny f in lista)
            {
                festmenyek.Add(f.Paintingid);
            }
            Console.WriteLine("Különböző festmények száma: " + festmenyek.Count);

        }

        // 6. feladat Határozza meg, melyik festményt bérelték ki a legtöbbször (a title mező alapján).
        public static void Feladat6()
        {
            var festmenyek = new Dictionary<string, int>();
            foreach (Festmeny f in lista)
            {
                if (festmenyek.ContainsKey(f.Title))
                {
                    festmenyek[f.Title]++;
                }
                else
                {
                    festmenyek[f.Title] = 1;
                }

            }

            var leggyakoribb = festmenyek.OrderByDescending(x => x.Value).First();
            Console.WriteLine("A legtöbbször bérelt festmény: " + leggyakoribb.Key + " (" + leggyakoribb.Value + " alkalommal)");
        }

        // 7. feladat Csoportosítsa a bérléseket az artist mező szerint, majd írja ki, melyik művészhez hány bérlés tartozott.

        public static void Feladat7()
        {
            var muveszek = new Dictionary<string, int>();
            foreach (Festmeny f in lista)
            {
                if (muveszek.ContainsKey(f.Artist))
                {
                    muveszek[f.Artist]++;
                }
                else
                {
                    muveszek[f.Artist] = 1;
                }

            }

            Console.WriteLine("Bérlések művészek szerint:");
            foreach (var muvesz in muveszek)
            {
                Console.WriteLine(muvesz.Key + ": " + muvesz.Value + " bérlés");
            }
        }

        //8. feladat Számítsa ki, átlagosan hány napig tartottak a bérlések 2024-ben.

        public static void Feladat8()
        {
            int osszNap = 0;
            foreach (Festmeny f in lista)
            {
                osszNap += (f.Enddate - f.Startdate).Days;
            }
            double atlag = (double)osszNap / lista.Count;
            Console.WriteLine("Átlagos bérlés időtartama: " + atlag.ToString("0.0") + " nap");
        }

        //9. feladat a legtöbb napra bérbe adott festmény címét és a napok számát.
        public static void Feladat9()
        {
            var legtobbNap = lista.OrderByDescending(f => (f.Enddate - f.Startdate).Days).First();
            Console.WriteLine("A legtöbb napra bérbe adott festmény: " + legtobbNap.Title + " (" + (legtobbNap.Enddate - legtobbNap.Startdate).Days + " nap)");
        }

        //10. feladat Készítsen egy új listát, amelybe azokat a bérléseket írja ki, amelyekben a teljes ár meghaladta a 100000 Ft-ot és írassa ki.
        //A listában minden bérlés egy sor legyen, és tartalmazza a festmény címét,
        //a művész nevét, a bérlés kezdetét és végét, valamint a teljes árat.
        public static void Feladat10()
        {
            var kivalasztott = lista.Where(f => f.Total_price > 100000).ToList();
            foreach (Festmeny f in kivalasztott)
            {
                string sor = $"{f.Title}, {f.Artist}, {f.Startdate.ToShortDateString()}, {f.Enddate.ToShortDateString()}, {f.Total_price} Ft";
                Console.WriteLine(sor);
            }
        }

        //11. feladat Készítsen egy új listát, amelybe azokat a bérléseket írja ki,
        //amelyekben a bérlés kezdete és vége ugyanabban a hónapban volt, és írassa ki.
        public static void Feladat11()
        {
            var kivalasztott = lista.Where(f => f.Startdate.Month == f.Enddate.Month && f.Startdate.Year == f.Enddate.Year).ToList();
            foreach (Festmeny f in kivalasztott)
            {
                string sor = $"{f.Title}, {f.Artist}, {f.Startdate.ToShortDateString()}, {f.Enddate.ToShortDateString()}, {f.Total_price} Ft";
                Console.WriteLine(sor);
            }
        }

        //12. feladat Az utolsó bérlés
        public static void Feladat12()
        {
            var utolsoBerles = lista.OrderByDescending(f => f.Enddate).First();
            Console.WriteLine("Az utolsó bérlés: " +utolsoBerles.Artist +" "+ utolsoBerles.Title + " (" + utolsoBerles.Enddate.ToShortDateString() + ")");
        }
    }
}
