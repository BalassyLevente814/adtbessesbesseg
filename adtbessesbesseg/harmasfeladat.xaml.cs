using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace adtbessesbesseg
{
    /// <summary>
    /// Interaction logic for harmasfeladat.xaml
    /// </summary>
    public partial class harmasfeladat : Window
    {
        List<string> sorok = new List<string>(); // itt tároljuk a fájl sorait
        int osszHossz = 0; // itt tároljuk a sorok összhosszát
        public harmasfeladat()
        {
            InitializeComponent();
            string utvonal = "ut.txt"; // a fájl neve, amit be akarunk olvasni
            if (!System.IO.File.Exists(utvonal)) // ellenőrizzük, hogy létezik-e a fájl
            {
                MessageBox.Show("Nem találom az ut.txt fájlt!");
                return;
            }
        }

        private void Beolvasas_Click(object sender, RoutedEventArgs e)
        {
            beolvas_btn.IsEnabled = false; // letiltjuk a gombot, hogy ne lehessen újra kattintani, amíg dolgozunk a fájllal
            string[] fajlSorok = System.IO.File.ReadAllLines("ut.txt"); // beolvassuk a fájl összes sorát egy tömbbe

            osszHossz = int.Parse(fajlSorok[0]); // az első sorban van az út hossza, azt eltároljuk

            for (int i = 1; i < fajlSorok.Length; i++) // a második sortól kezdve beolvassuk a többi sort a listába
            {
                sorok.Add(fajlSorok[i]);
            }

            eredmenyBox.Text = "Beolvasva! Sorok száma: " + sorok.Count; // kiírjuk, hogy hány sort olvastunk be
            eredmenyBox.Text += "\nÚt hossza: " + osszHossz + " méter"; // kiírjuk az út hosszát is
        }

        private void Telepulesek_Click(object sender, RoutedEventArgs e)
        {
            if (sorok.Count == 0) // ha még nem olvastuk be a fájlt, akkor nem tudunk vizsgálódni, ezért egy hibaüzenetet jelenítünk meg, és visszatérünk a függvényből, hogy ne folytassuk a vizsgálódást
            {
                MessageBox.Show("Előbb olvasd be a fájlt!");
                return;
            }
            eredmenyBox.Text = "2. feladat\nA települések neve:\n"; // kiírjuk a második feladat szövegét

            for (int i = 0; i < sorok.Count; i++) // végigmegyünk a sorokon
            {
                string[] reszek = sorok[i].Split(' '); // szétválasztjuk a sort szóközöknél, így egy tömböt kapunk, amiben az egyes részek vannak
                string masodikResz = reszek[1]; // a második részben van a település neve, azt eltároljuk egy változóban

                int szam; // egy változó, amiben megpróbáljuk tárolni a második részt számként, ha lehet (most csak azert van mert a TryParse-nek kell, egyebkent nem erdekel minket az erteke, csak hogy True v. False)
                bool szamE = int.TryParse(masodikResz, out szam); // megpróbáljuk átalakítani a második részt számra, ha sikerül, akkor szamE true lesz, ha nem, akkor false lesz

                if (masodikResz != "#" && masodikResz != "]" && masodikResz != "%" && szamE == false) // ha a második rész nem egy speciális karakter és nem is egy szám, akkor csak szöveg lehet tehát városnév
                {
                    eredmenyBox.Text += masodikResz + "\n"; // hozzáfűzzük a település nevét az eredmény szövegéhez, és egy új sort is kezdünk
                }
            }
        }

        private void MinSebesseg_Click(object sender, RoutedEventArgs e)
        {
            if (sorok.Count == 0) // ha még nem olvastuk be a fájlt, akkor nem tudunk vizsgálódni, ezért egy hibaüzenetet jelenítünk meg, és visszatérünk a függvényből, hogy ne folytassuk a vizsgálódást
            {
                MessageBox.Show("Előbb olvasd be a fájlt!");
                return;
            }

            if (kmBevitel.Text == "")
            {
                // ha a km mező üres, akkor nem tudjuk kiszámolni a minimum sebességet, ezért egy hibaüzenetet jelenítünk meg, és visszatérünk a függvényből, hogy ne folytassuk a vizsgálódást
                MessageBox.Show("Kérem adjon meg egy számot a km mezőbe!");
                return;
            }

            double km = double.Parse(kmBevitel.Text); // beolvassuk a km értékét, amit a felhasználó megadott, és átalakítjuk méterre, mert a fájlban a távolságok méterben vannak megadva

            if (km <= 0)
            {
                MessageBox.Show("Kérem adjon meg egy pozitív számot a km mezőbe!"); //hibaüzenet, ha 0-t vagy negatív számot ad meg a felhasználó, mert az értéknek pozitívnak kell lennie, hogy értelmes legyen a vizsgálódás
                return;
            } 
            int celTavolsag = (int)(km * 1000); // kiszámoljuk a cél távolságot méterben, hogy tudjuk, meddig kell vizsgálódnunk a fájlban

            int minSebesseg = 90; 
            int aktivTabla = -1;       // -1 = nincs aktív tábla
            bool bentVagyunk = false; // true = bent vagyunk a településen, false = nem vagyunk bent

            for (int i = 0; i < sorok.Count; i++) // végigmegyünk a sorokon
            {
                string[] reszek = sorok[i].Split(' '); // szétválasztjuk a sort szóközöknél, így egy tömböt kapunk, amiben az egyes részek vannak
                int tavolsag = int.Parse(reszek[0]); // az első részben van a távolság, azt átalakítjuk számmá, hogy tudjuk összehasonlítani a cél távolsággal
                string masodikResz = reszek[1]; // a második részben van a település neve vagy a tábla típusa, azt eltároljuk egy változóban, hogy később megvizsgálhassuk, hogy milyen tábla van ott, vagy hogy bent vagyunk-e a településen

                if (tavolsag <= celTavolsag) // csak akkor vizsgálódunk, ha még nem értük el a cél távolságot, ha már túlmentünk rajta, akkor nem érdekel minket, hogy mi van ott, mert az már nem befolyásolja a sebességünket
                {
                    int szam; // egy változó, amiben megpróbáljuk tárolni a második részt számként, ha lehet
                    bool szamE = int.TryParse(masodikResz, out szam); // megpróbáljuk átalakítani a második részt számra, ha sikerül, akkor szamE true lesz, ha nem, akkor false lesz, és a szam változóban lesz a szám értéke, ha sikerült az átalakítás, ha nem a szam 0 lesz.

                    if (szamE == true) // ha a második rész egy szám, akkor az egy sebességkorlátozó tábla, és a szam változóban van a sebesség értéke, azt eltároljuk az aktivTabla változóban, hogy tudjuk, hogy most milyen sebességkorlátozás van érvényben
                    {
                        aktivTabla = szam;
                    }
                    else if (masodikResz == "#" || masodikResz == "%") // ha a második rész egy # vagy egy %, akkor vagy kereszteződés van, vagy egy sebességkorlátozás vége, mindkettő azt jelenti, hogy nincs aktív tábla, tehát visszaállítjuk az aktivTabla változót -1-re, hogy jelezzük, hogy nincs aktív tábla
                    {
                        aktivTabla = -1;
                    }
                    else if (masodikResz == "]") // ha a második rész egy ], akkor az azt jelenti, hogy elhagytuk a települést, tehát nem vagyunk bent a településen, ezért a bentVagyunk változót false-ra állítjuk, hogy jelezzük, hogy már nem vagyunk bent a településen
                    {
                        bentVagyunk = false;
                        aktivTabla = -1;
                    }
                    else
                    {
                        bentVagyunk = true; // ha a második rész nem egy szám és nem egy speciális karakter, akkor csak szöveg lehet tehát városnév, ami azt jelenti hogy, bent vagyunk, ezért a bentVagyunk változót true-ra állítjuk, hogy jelezzük, hogy most bent vagyunk a településen
                    }

                    int jelenlegiSebesseg;
                    if (aktivTabla != -1) // ha van aktív tábla, akkor a jelenlegi sebesség az aktivTabla értéke lesz, mert az a sebességkorlátozás érvényben van
                    {
                        jelenlegiSebesseg = aktivTabla;
                    }
                    else if (bentVagyunk == true) // ha nincs aktív tábla, de bent vagyunk a településen, akkor a jelenlegi sebesség 50 km/h lesz, mert ez a megengedett sebesség a településeken belül
                    {
                        jelenlegiSebesseg = 50;
                    }
                    else // ha nincs aktív tábla és nem vagyunk bent a településen, akkor a jelenlegi sebesség 90 km/h lesz, mert ez a megengedett sebesség a településeken kívül
                    {
                        jelenlegiSebesseg = 90;
                    }

                    if (jelenlegiSebesseg < minSebesseg) // ha a jelenlegi sebesség kisebb, mint a minimum sebesség, akkor frissítjük a minimum sebesség értékét a jelenlegi sebességre, mert az a legalacsonyabb megengedett sebesség, amit eddig találtunk
                    {
                        minSebesseg = jelenlegiSebesseg;
                    }
                }
            }

            eredmenyBox.Text = "3. feladat\n";
            eredmenyBox.Text += "Az első " + km + " km-en " + minSebesseg + " km/h volt a legalacsonyabb megengedett sebesség."; // kiírjuk a harmadik feladat szövegét, és a minimum sebesség értékét, amit megtaláltunk
        }
    }
}
