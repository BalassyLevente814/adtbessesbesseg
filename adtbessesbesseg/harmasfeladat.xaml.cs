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
    /// 

    public class Varos
    {
        public string Nev;
        public int Kezdet;
        public int Veg;
    }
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

        private void VarosAdatok_Click(object sender, RoutedEventArgs e)
        {
            if (sorok.Count == 0) // ha még nem olvastuk be a fájlt, akkor nem tudunk vizsgálódni, ezért egy hibaüzenetet jelenítünk meg, és visszatérünk a függvényből, hogy ne folytassuk a vizsgálódást
            {
                MessageBox.Show("Előbb olvasd be a fájlt!");
                return;
            }

            if (varosBevitel.Text == "") // ha a városnév mező üres, akkor nem tudjuk megkeresni a város adatait, ezért egy hibaüzenetet jelenítünk meg, és visszatérünk a függvényből, hogy ne folytassuk a vizsgálódást
            {
                MessageBox.Show("Adj meg egy városnevet!");
                return;
            }

            string keresettVaros = varosBevitel.Text; // eltároljuk a keresett város nevét egy változóban, hogy később meg tudjuk vizsgálni, hogy melyik sorban van ez a városnév, és hogy megtaláltuk-e egyáltalán a várost a fájlban, mert ha nem találjuk meg, akkor nem tudunk adatokat szolgáltatni róla, és egy hibaüzenetet kell megjelenítenünk
            bool bentVagyunk = false; // egy változó, ami jelzi, hogy bent vagyunk-e a keresett városban, ez akkor lesz true, amikor megtaláljuk a város nevét a fájlban, és false lesz, amikor elhagyjuk a várost egy ] karakterrel, mert csak akkor érdekelnek minket a sebességkorlátozó táblák és a településen belüli szakasz hossza, amikor bent vagyunk a keresett városban
            int tablaDb = 0; // egy változó, amiben számoljuk, hogy hány sebességkorlátozó tábla van a keresett városban, ezt minden olyan sorban növeljük, ahol bent vagyunk a keresett városban, és egy számot találunk a második részben, mert az egy sebességkorlátozó tábla, és csak akkor számoljuk, ha bent vagyunk a keresett városban, mert csak azok a táblák érdekelnek minket, amelyek a keresett városban vannak
            int varosKezdet = 0; // egy változó, amiben eltároljuk, hogy mikor kezdtük el a keresett városban vezetni, ezt frissítjük minden olyan sorban, ahol megtaláljuk a keresett város nevét a második részben, mert az azt jelenti, hogy beléptünk a keresett városba, és a varosKezdet változó értékét a jelenlegi távolságra állítjuk, hogy jelezzük, hogy most bent vagyunk a keresett városban, és hogy innen kezdve kell számolnunk a településen belüli szakasz hosszát, amíg el nem hagyjuk a várost egy ] karakterrel
            int varosHossz = 0; // egy változó, amiben eltároljuk, hogy a keresett városban belül hány métert vezetünk, ezt növeljük minden olyan sorban, ahol bent vagyunk a keresett városban, és egy ] karaktert találunk a második részben, mert az azt jelenti, hogy elhagytuk a keresett várost, és a varosHossz változó értékét növeljük a jelenlegi távolság és a varosKezdet változó értékének különbségével, mert az a keresett városban belüli szakasz hossza
            bool megtalaltuk = false; // egy változó, ami jelzi, hogy megtaláltuk-e a keresett várost a fájlban, ez akkor lesz true, amikor megtaláljuk a város nevét a fájlban, és false marad, ha nem találjuk meg a várost a fájlban, mert ha nem találjuk meg, akkor nem tudunk adatokat szolgáltatni róla, és egy hibaüzenetet kell megjelenítenünk, hogy nincs ilyen nevű város

            for (int i = 0; i < sorok.Count; i++)
            {
                string[] reszek = sorok[i].Split(' '); // szétválasztjuk a sort szóközöknél, így egy tömböt kapunk, amiben az egyes részek vannak
                int tavolsag = int.Parse(reszek[0]); // az első részben van a távolság, azt átalakítjuk számmá, hogy tudjuk összehasonlítani a város kezdetének távolságával, és hogy tudjuk növelni a varosHossz változó értékét a különbséggel, amikor elhagyjuk a keresett várost egy ] karakterrel
                string masodikResz = reszek[1]; // a második részben van a keresett város, a város vége ] karakter, vagy egy sebességkorlátozó tábla típusa, ezeket eltároljuk egy változóban, hogy később megvizsgálhassuk, hogy beléptünk-e a keresett városba, vagy elhagytuk-e a keresett várost, vagy hogy van-e sebességkorlátozó tábla a keresett városban, és ennek megfelelően frissíthessük a bentVagyunk, tablaDb, varosKezdet és varosHossz változó értékét

                int szam;
                bool szamE = int.TryParse(masodikResz, out szam); // megpróbáljuk átalakítani a második részt számra, ha sikerül, akkor szamE true lesz, ha nem, akkor false lesz, és a szam változóban lesz a szám értéke, ha sikerült az átalakítás, ha nem a szam 0 lesz. Ezt azért csináljuk, hogy meg tudjuk különböztetni a település neveket a speciális karakterektől és a számoktól, mert csak a település nevek jelzik a településen belüli vezetést, a speciális karakterek és a számok nem

                if (masodikResz == keresettVaros) // ha a második rész megegyezik a keresett város nevével, akkor megtaláltuk a keresett várost, ezért a bentVagyunk változó értékét true-ra állítjuk, hogy jelezzük, hogy most bent vagyunk a keresett városban, és a varosKezdet változó értékét a jelenlegi távolságra állítjuk, hogy jelezzük, hogy innen kezdve kell számolnunk a településen belüli szakasz hosszát, amíg el nem hagyjuk a várost egy ] karakterrel
                {
                    bentVagyunk = true;
                    varosKezdet = tavolsag;
                    megtalaltuk = true;
                }
                else if (masodikResz == "]" && bentVagyunk == true) // ha a második rész egy ] karakter, és bent vagyunk a keresett városban, akkor elhagytuk a keresett várost, ezért a varosHossz változó értékét növeljük a jelenlegi távolság és a varosKezdet változó értékének különbségével, mert az a keresett városban belüli szakasz hossza, amit most elhagytunk, és a bentVagyunk változó értékét false-ra állítjuk, hogy jelezzük, hogy már nem vagyunk bent a keresett városban
                {
                    varosHossz = tavolsag - varosKezdet;
                    bentVagyunk = false;
                }
                else if (szamE == true && bentVagyunk == true) // ha a második rész egy szám, és bent vagyunk a keresett városban, akkor az egy sebességkorlátozó tábla, ami azt jelenti, hogy növelnünk kell a tablaDb változó értékét eggyel, hogy számoljuk, hogy hány sebességkorlátozó tábla van a keresett városban
                {
                    tablaDb++;
                }
            }

            if (megtalaltuk == false) // ha a megtalaltuk változó értéke false maradt, akkor nem találtuk meg a keresett várost a fájlban, ezért egy hibaüzenetet jelenítünk meg, hogy nincs ilyen nevű város, és visszatérünk a függvényből, hogy ne folytassuk a vizsgálódást, mert nincs értelme tovább vizsgálódni, ha nem találtuk meg a keresett várost
            {
                eredmenyBox.Text = "Nincs ilyen nevű város!";
                return;
            }

            eredmenyBox.Text = "5. feladat\n";
            eredmenyBox.Text += "A sebességkorlátozó táblák száma: " + tablaDb + "\n"; // kiírjuk az ötödik feladat szövegét, és a sebességkorlátozó táblák számát, amit megtaláltunk a keresett városban
            eredmenyBox.Text += "Az út hossza a településen belül " + varosHossz + " méter."; // kiírjuk a keresett városban belüli vezetés hosszát méterben, amit kiszámoltunk a varosHossz változó értékéből
        }

        private void Legkozelebbi_Click(object sender, RoutedEventArgs e)
        {
            if (sorok.Count == 0) // ha még nem olvastuk be a fájlt, akkor nem tudunk vizsgálódni, ezért egy hibaüzenetet jelenítünk meg, és visszatérünk a függvényből, hogy ne folytassuk a vizsgálódást
            {
                MessageBox.Show("Előbb olvasd be a fájlt!");
                return;
            }

            if (szomszedBevitel.Text == "") // ha a városnév mező üres, akkor nem tudjuk megkeresni a várost, aminek a legközelebbi szomszédját keressük, ezért egy hibaüzenetet jelenítünk meg, és visszatérünk a függvényből, hogy ne folytassuk a vizsgálódást
            {
                MessageBox.Show("Adj meg egy városnevet!");
                return;
            }

            // Városok összegyűjtése
            List<Varos> varosok = new List<Varos>(); // itt tároljuk a városokat, amiket a fájlban találunk, egy Varos osztály példányaként, amiben eltároljuk a város nevét, a kezdeti távolságát és a végső távolságát, hogy később meg tudjuk vizsgálni, hogy melyik város van közelebb a keresett városhoz
            Varos aktualis = null; // egy változó, amiben tároljuk az aktuális várost, amit éppen vizsgálunk a fájlban, amikor megtaláljuk a város nevét, akkor létrehozunk egy új Varos példányt, és eltároljuk benne a város nevét és a kezdeti távolságát, majd amikor elhagyjuk a várost egy ] karakterrel, akkor frissítjük az aktuális Varos példány végső távolságát, és hozzáadjuk a varosok listához, hogy összegyűjtsük az összes várost a fájlban

            for (int i = 0; i < sorok.Count; i++)
            {
                string[] reszek = sorok[i].Split(' '); // szétválasztjuk a sort szóközöknél, így egy tömböt kapunk, amiben az egyes részek vannak
                int tavolsag = int.Parse(reszek[0]); // az első részben van a távolság, azt átalakítjuk számmá, hogy tudjuk összehasonlítani a város kezdetének és végének távolságával, és hogy meg tudjuk vizsgálni, hogy melyik város van közelebb a keresett városhoz
                string masodikResz = reszek[1]; // a második részben van a város neve, vagy a város vége ] karakter, ezeket eltároljuk egy változóban, hogy később megvizsgálhassuk, hogy beléptünk-e egy városba, vagy elhagytunk-e egy várost, és ennek megfelelően frissíthessük az aktualis Varos példány értékeit, és hogy meg tudjuk vizsgálni, hogy melyik város van közelebb a keresett városhoz

                int szam;
                bool szamE = int.TryParse(masodikResz, out szam); // megpróbáljuk átalakítani a második részt számra, ha sikerül, akkor szamE true lesz, ha nem, akkor false lesz, és a szam változóban lesz a szám értéke, ha sikerült az átalakítás, ha nem a szam 0 lesz. Ezt azért csináljuk, hogy meg tudjuk különböztetni a település neveket a speciális karakterektől és a számoktól, mert csak a település nevek jelzik a településen belüli vezetést, a speciális karakterek és a számok nem

                if (szamE == false && masodikResz != "#" && masodikResz != "]" && masodikResz != "%") // ha a második rész nem egy szám és nem egy speciális karakter, akkor csak szöveg lehet tehát városnév, ami azt jelenti, hogy beléptünk egy városba, ezért létrehozunk egy új Varos példányt, és eltároljuk benne a város nevét és a kezdeti távolságát, majd az aktualis változó értékét erre a Varos példányra állítjuk, hogy jelezzük, hogy most ezt a várost vizsgáljuk
                {
                    aktualis = new Varos();
                    aktualis.Nev = masodikResz;
                    aktualis.Kezdet = tavolsag;
                }
                else if (masodikResz == "]" && aktualis != null) // ha a második rész egy ] karakter, és van egy aktuális városunk, akkor elhagytuk ezt a várost, ezért frissítjük az aktualis Varos példány végső távolságát a jelenlegi távolságra, és hozzáadjuk a varosok listához, hogy összegyűjtsük az összes várost a fájlban, majd az aktualis változó értékét null-ra állítjuk, hogy jelezzük, hogy már nem vizsgálunk egy várost sem
                {
                    aktualis.Veg = tavolsag;
                    varosok.Add(aktualis);
                    aktualis = null;
                }
            }

            // Keresett város indexének megkeresése
            string keresett = szomszedBevitel.Text; // az keresett város neve
            int index = -1; // egy változó, amiben tároljuk a keresett város indexét a varosok listában, ez akkor lesz -1, ha nem találjuk meg a keresett várost a listában, és egy pozitív szám lesz, ha megtaláljuk a keresett várost a listában, és ez a szám lesz a keresett város indexe a varosok listában, amit később használni fogunk, hogy megvizsgáljuk, hogy melyik város van közelebb a keresett városhoz

            for (int i = 0; i < varosok.Count; i++)
            {
                if (varosok[i].Nev == keresett) // ha a varosok listában az i-edik város neve megegyezik a keresett város nevével, akkor megtaláltuk a keresett várost a listában, ezért a index változó értékét i-re állítjuk, hogy jelezzük, hogy megtaláltuk a keresett várost a listában, és hogy ez az i lesz a keresett város indexe a varosok listában, amit később használni fogunk, hogy megvizsgáljuk, hogy melyik város van közelebb a keresett városhoz
                {
                    index = i;
                }
            }

            if (index == -1) // ha a index változó értéke -1 maradt, akkor nem találtuk meg a keresett várost a varosok listában, ezért egy hibaüzenetet jelenítünk meg, hogy nincs ilyen nevű város, és visszatérünk a függvényből, hogy ne folytassuk a vizsgálódást, mert nincs értelme tovább vizsgálódni, ha nem találtuk meg a keresett várost
            {
                eredmenyBox.Text = "Nincs ilyen nevű város!";
                return;
            }

            // Szomszédok távolságának kiszámítása
            string legkozelebbi = ""; // egy változó, amiben tároljuk a legközelebbi város nevét, ezt frissítjük minden olyan esetben, amikor találunk egy várost, ami közelebb van a keresett városhoz, mint az eddig legközelebbi város, és a minTavolsag változó értékét is frissítjük a legközelebbi város távolságával, hogy tudjuk, hogy milyen távolságot kell túlszárnyalnia egy újabb városnak ahhoz, hogy közelebb legyen a keresett városhoz, mint az eddig legközelebbi város
            int minTavolsag = int.MaxValue; // egy változó, amiben tároljuk a legközelebbi város távolságát a keresett várostól, ezt frissítjük minden olyan esetben, amikor találunk egy várost, ami közelebb van a keresett városhoz, mint az eddig legközelebbi város, és a legkozelebbi változó értékét is frissítjük a legközelebbi város nevével, hogy tudjuk, hogy melyik város a legközelebbi a keresett városhoz

            if (index > 0) // ha a keresett város indexe nagyobb, mint 0, akkor van egy város előtte a listában, ezért kiszámoljuk a távolságot a keresett város kezdeti távolsága és az előtte lévő város végső távolsága között, mert ez a két város közötti szabad szakasz hossza, és ha ez a távolság kisebb, mint a minTavolsag változó értéke, akkor frissítjük a minTavolsag változó értékét erre a távolságra, és a legkozelebbi változó értékét az előtte lévő város nevére, hogy jelezzük, hogy most ez az előtte lévő város a legközelebbi város a keresett városhoz
            {
                int tavolsag = varosok[index].Kezdet - varosok[index - 1].Veg;
                if (tavolsag < minTavolsag)
                {
                    minTavolsag = tavolsag;
                    legkozelebbi = varosok[index - 1].Nev;
                }
            }

            if (index < varosok.Count - 1) // ha a keresett város indexe kisebb, mint a varosok lista utolsó indexe, akkor van egy város utána a listában, ezért kiszámoljuk a távolságot a keresett város végső távolsága és az utána lévő város kezdeti távolsága között, mert ez a két város közötti szabad szakasz hossza, és ha ez a távolság kisebb, mint a minTavolsag változó értéke, akkor frissítjük a minTavolsag változó értékét erre a távolságra, és a legkozelebbi változó értékét az utána lévő város nevére, hogy jelezzük, hogy most ez az utána lévő város a legközelebbi város a keresett városhoz
            {
                int tavolsag = varosok[index + 1].Kezdet - varosok[index].Veg;
                if (tavolsag < minTavolsag)
                {
                    minTavolsag = tavolsag;
                    legkozelebbi = varosok[index + 1].Nev;
                }
            }

            eredmenyBox.Text = "6. feladat\n";
            eredmenyBox.Text += "A legközelebbi település: " + legkozelebbi; // kiírjuk a hatodik feladat szövegét, és a legközelebbi város nevét, amit megtaláltunk a keresett városhoz
        }
    }
}
