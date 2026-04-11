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
        }

        private void FajlKivalasztas_Click(object sender, RoutedEventArgs e)
        {
            
            Microsoft.Win32.OpenFileDialog dialog = new Microsoft.Win32.OpenFileDialog(); // létrehozunk egy fájl megnyitására szolgáló párbeszédablakot
            dialog.Filter = "Szöveges fájl (*.txt)|*.txt"; // beállítjuk a fájltípus szűrőt, hogy csak szöveges fájlokat lehessen kiválasztani, így megkönnyítjük a felhasználó dolgát, és csökkentjük a hibalehetőséget, hogy véletlenül egy nem szöveges fájlt válasszon ki

            bool? eredmeny = dialog.ShowDialog(); // megjelenítjük a párbeszédablakot, és eltároljuk az eredményét egy változóban, ami true lesz, ha a felhasználó kiválasztott egy fájlt és rákattintott az OK gombra, false lesz, ha a felhasználó rákattintott a Mégse gombra, és null lesz, ha valami hiba történt a párbeszédablak megjelenítése közben

            if (eredmeny == true) // ha a felhasználó kiválasztott egy fájlt és rákattintott az OK gombra, akkor a dialog.FileName tulajdonságban lesz a kiválasztott fájl útvonala, azt eltároljuk a fajlUtvonal TextBox-ban, hogy lássuk, melyik fájlt választottuk ki, és később használni tudjuk a beolvasásnál
            {
                fajlUtvonal.Text = dialog.FileName;
            }
            else if (eredmeny == false) // ha a felhasználó rákattintott a Mégse gombra, akkor nem választott ki fájlt, ezért egy hibaüzenetet jelenítünk meg, hogy tudja, hogy nem választott ki fájlt, és hogy előbb válasszon ki egy fájlt, hogy tudjuk folytatni a műveleteket
            {
                MessageBox.Show("Nem választottál ki fájlt!");
            }
             else
            {
                MessageBox.Show("Hiba történt a fájl kiválasztása közben!");
            }
        }

        private void Beolvasas_Click(object sender, RoutedEventArgs e)
        {
            if (fajlUtvonal.Text == "") // ha a fájl útvonala mező üres, akkor nem tudunk beolvasni semmit, ezért egy hibaüzenetet jelenítünk meg, és visszatérünk a függvényből, hogy ne folytassuk a beolvasást
            {
                MessageBox.Show("Előbb válassz ki egy fájlt!");
                return;
            }
            Beolvasas_btn.IsEnabled = false; // letiltjuk a gombot, hogy ne lehessen újra kattintani, amíg dolgozunk a fájllal
            if (!Beolvasas_btn.IsEnabled == true)
            {
                Kivalasztas_btn.IsEnabled = false; // ha már beolvastuk a fájlt, akkor letiltjuk a fájl kiválasztás gombot, hogy ne lehessen újra kiválasztani egy másik fájlt, mert az összezavarhatja a program működését, és hibákat okozhat a későbbi műveletekben
            }
            string[] fajlSorok = System.IO.File.ReadAllLines(fajlUtvonal.Text); // beolvassuk a fájl sorait egy tömbbe, ahol minden elem egy sor lesz a fájlból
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
                MessageBox.Show("Kérem adjon meg egy pozitív számot a km mezőbe!");
                return;
            }

            double km = double.Parse(kmBevitel.Text.Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture); // beolvassuk a km mező értékét, és átalakítjuk számmá, hogy tudjuk használni a számításokhoz, a Replace függvénnyel biztosítjuk, hogy a tizedes jel pont legyen, mert a double.Parse csak így tudja helyesen értelmezni a számot, függetlenül attól, hogy milyen helyi beállítások vannak a gépen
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

        private void Arany_Click(object sender, RoutedEventArgs e)
        {
            if (sorok.Count == 0) // ha még nem olvastuk be a fájlt, akkor nem tudunk vizsgálódni, ezért egy hibaüzenetet jelenítünk meg, és visszatérünk a függvényből, hogy ne folytassuk a vizsgálódást
            {
                MessageBox.Show("Előbb olvasd be a fájlt!");
                return;
            }

            int varosiMeter = 0; // itt tároljuk, hogy hány métert vezetünk településen belül, ezt fogjuk növelni minden olyan sorban, ahol bent vagyunk a településen, és egy ] karaktert találunk, ami azt jelenti, hogy elhagytuk a települést, tehát a varosiMeter változó értékét növeljük a jelenlegi távolság és a város kezdetének távolságának különbségével, mert az a településen belüli szakasz hossza
            int varosKezdet = 0; // itt tároljuk, hogy mikor kezdtük el a településen belüli vezetést, ezt fogjuk frissíteni minden olyan sorban, ahol bent vagyunk a településen, és egy városnév szerepel, ami azt jelenti, hogy beléptünk a településre, tehát a varosKezdet változó értékét a jelenlegi távolságra állítjuk, mert az a településen belüli vezetés kezdete

            for (int i = 0; i < sorok.Count; i++)
            {
                string[] reszek = sorok[i].Split(' '); // szétválasztjuk a sort szóközöknél, így egy tömböt kapunk, amiben az egyes részek vannak
                int tavolsag = int.Parse(reszek[0]); // az első részben van a távolság, azt átalakítjuk számmá, hogy tudjuk összehasonlítani a város kezdetének távolságával, és hogy tudjuk növelni a varosiMeter változó értékét a különbséggel, amikor elhagyjuk a települést
                string masodikResz = reszek[1]; // a második részben van vagy a település neve (szóval a kezdet) és a ] karakter, ami a település vége, ezeket eltároljuk egy változóban, hogy később megvizsgálhassuk, hogy beléptünk-e a településre, vagy elhagytuk-e a települést, és ennek megfelelően frissíthessük a varosKezdet és varosiMeter változó értékét

                int szam;
                bool szamE = int.TryParse(masodikResz, out szam); // megpróbáljuk átalakítani a második részt számra, ha sikerül, akkor szamE true lesz, ha nem, akkor false lesz, és a szam változóban lesz a szám értéke, ha sikerült az átalakítás, ha nem a szam 0 lesz. Ezt azért csináljuk, hogy meg tudjuk különböztetni a település neveket a speciális karakterektől és a számoktól, mert csak a település nevek jelzik a településen belüli vezetést, a speciális karakterek és a számok nem

                if (szamE == false && masodikResz != "#" && masodikResz != "]" && masodikResz != "%")
                {
                    varosKezdet = tavolsag; // ha a második rész nem egy szám és nem egy speciális karakter, akkor csak szöveg lehet tehát városnév, ami azt jelenti, hogy beléptünk a településre, ezért a varosKezdet változó értékét a jelenlegi távolságra állítjuk, hogy jelezzük, hogy most bent vagyunk a településen, és hogy innen kezdve kell számolnunk a településen belüli vezetést, amíg el nem hagyjuk a települést egy ] karakterrel
                }
                else if (masodikResz == "]")
                {
                    varosiMeter += tavolsag - varosKezdet; // ha a második rész egy ], akkor az azt jelenti, hogy elhagytuk a települést, tehát növeljük a varosiMeter változó értékét a jelenlegi távolság és a város kezdetének távolságának különbségével, mert az a településen belüli szakasz hossza, amit most elhagytunk, és hozzáadjuk a varosiMeter változó értékéhez, hogy összesítsük, hogy hány métert vezetünk településen belül
                }
            }

            double szazalek = (double)varosiMeter / osszHossz * 100; // kiszámoljuk, hogy a településen belüli vezetés hány százaléka az összes vezetésnek, ehhez elosztjuk a varosiMeter változó értékét az osszHossz változó értékével, hogy megkapjuk a településen belüli vezetés arányát, majd megszorozzuk 100-zal, hogy százalékban kapjuk meg az eredményt

            eredmenyBox.Text = "4. feladat\n";
            eredmenyBox.Text += "Az út " + szazalek.ToString("F2") + " százaléka vezet településen belül."; // kiírjuk a negyedik feladat szövegét, és a településen belüli vezetés arányát százalékban, két tizedesjegyre formázva
        }
    }
}
