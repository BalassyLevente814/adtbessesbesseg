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
        List<string> sorok = new List<string>(); // a fájl adatsorai
        int osszHossz = 0; // az út teljes hossza méterben
        public harmasfeladat()
        {
            InitializeComponent();
        }

        private void FajlKivalasztas_Click(object sender, RoutedEventArgs e)
        {
            
            Microsoft.Win32.OpenFileDialog dialog = new Microsoft.Win32.OpenFileDialog(); // fájlböngésző ablak
            dialog.Filter = "Szöveges fájl (*.txt)|*.txt"; // csak .txt fájlok jelenjenek meg

            bool? eredmeny = dialog.ShowDialog(); // megnyitja az ablakot, true ha választott fájlt, false ha MÉGSE, null ha bezárja

            if (eredmeny == true)  // ha választott fájlt, elmentjük az útvonalát
            {
                fajlUtvonal.Text = dialog.FileName;
            }
            else if (eredmeny == false) // ha a felhasználó rákattintott a Mégse gombra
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
            if (fajlUtvonal.Text == "") // ha nincs fájl kiválasztva, akkor nem indul el semmi
            {
                MessageBox.Show("Előbb válassz ki egy fájlt!");
                return;
            }
            Beolvasas_btn.IsEnabled = false; // beolvasás után letiltjuk a gombot
            if (!Beolvasas_btn.IsEnabled == true)
            {
                Kivalasztas_btn.IsEnabled = false; // ha már beolvastuk a fájlt, akkor letiltjuk a fájl kiválasztás gombot is
            }
            string[] fajlSorok = System.IO.File.ReadAllLines(fajlUtvonal.Text); // // beolvassuk az összes sort
            osszHossz = int.Parse(fajlSorok[0]); //// az első sor az út hossza

            for (int i = 1; i < fajlSorok.Length; i++) // 1-től indulunk, mert a 0. az úthossz
            {
                sorok.Add(fajlSorok[i]);
            }

            eredmenyBox.Text = "Beolvasva! Sorok száma: " + sorok.Count; // kiírjuk, hogy hány sort olvastunk be
            eredmenyBox.Text += "\nÚt hossza: " + osszHossz + " méter"; // kiírjuk az út hosszát is
        }

        private void Telepulesek_Click(object sender, RoutedEventArgs e)
        {
            if (sorok.Count == 0) // ha még nincs beolvasva a fájl, akkor nem indul el semmi
            {
                MessageBox.Show("Előbb olvasd be a fájlt!");
                return;
            }
            eredmenyBox.Text = "2. feladat\nA települések neve:\n"; // kiírjuk a második feladat szövegét

            for (int i = 0; i < sorok.Count; i++) // végigmegyünk a sorokon
            {
                string[] reszek = sorok[i].Split(' '); // szétvágjuk a sort szóközönél: [távolság, érték]
                string masodikResz = reszek[1]; // az érték: szám, városnév, # ] vagy %

                int szam; // csak a TryParse miatt kell, az értékét nem használjuk
                bool szamE = int.TryParse(masodikResz, out szam); // megvizsgáljuk, hogy szám-e

                if (masodikResz != "#" && masodikResz != "]" && masodikResz != "%" && szamE == false)// ha nem speciális karakter és nem szám, tehát városnév
                {
                    eredmenyBox.Text += masodikResz + "\n"; // hozzáfűzzük a település nevét az eredmény szövegéhez, és egy új sort is kezdünk
                }
            }
        }

        private void MinSebesseg_Click(object sender, RoutedEventArgs e)
        {
            if (sorok.Count == 0) // ha még nincs beolvasva a fájl, akkor nem indul el semmi
            {
                MessageBox.Show("Előbb olvasd be a fájlt!");
                return;
            }

            if (kmBevitel.Text == "")
            {
                // ha a km mező üres, akkor nem tudjuk kiszámolni a minimum sebességet
                MessageBox.Show("Kérem adjon meg egy pozitív számot a km mezőbe!");
                return;
            }

            double km = double.Parse(kmBevitel.Text.Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture); // vesszőt pontra cserélünk
            if (km <= 0)
            {
                MessageBox.Show("Kérem adjon meg egy pozitív számot a km mezőbe!"); //hibaüzenet, ha 0-t vagy negatív számot ad meg a felhasználó, mert az értéknek pozitívnak kell lennie
                return;
            } 
            int celTavolsag = (int)(km * 1000);// km-t méterre váltjuk

            int minSebesseg = 90; // a legkisebb talált sebesség, kintről indulunk
            int aktivTabla = -1;       // az aktuálisan érvényes tábla értéke, -1 = nincs tábla
            bool bentVagyunk = false; // városon belül vagyunk-e éppen

            for (int i = 0; i < sorok.Count; i++) // végigmegyünk a sorokon
            {
                string[] reszek = sorok[i].Split(' '); // szétvágjuk a sort szóközönél: [távolság, érték]
                int tavolsag = int.Parse(reszek[0]); // az első részben van a távolság, azt átalakítjuk számmá, hogy tudjuk összehasonlítani a cél távolsággal
                string masodikResz = reszek[1]; // az érték: szám, városnév, # ] vagy %

                if (tavolsag <= celTavolsag) // csak a vizsgált szakaszon belüli sorokat dolgozzuk fel
                {
                    int szam; // egy változó, amiben megpróbáljuk tárolni a második részt számként, ha lehet
                    bool szamE = int.TryParse(masodikResz, out szam); // megvizsgáljuk, hogy szám-e

                    if (szamE == true) // ha a második rész egy szám
                    {
                        aktivTabla = szam;  // új sebességtábla lép érvénybe
                    }
                    else if (masodikResz == "#" || masodikResz == "%") // ha a második rész egy # vagy egy %, akkor vagy kereszteződés van, vagy egy sebességkorlátozás vége
                    {
                        aktivTabla = -1; // kereszteződés vagy feloldás: visszaáll az alapra

                    }
                    else if (masodikResz == "]") // ha a második rész egy ], akkor az azt jelenti, hogy elhagytuk a települést
                    {
                        bentVagyunk = false;
                        aktivTabla = -1; // városból kijöttünk, minden visszaáll

                    }
                    else
                    {
                        bentVagyunk = true; // városba értünk
                    }

                    int jelenlegiSebesseg;
                    if (aktivTabla != -1) // ha van aktív tábla, akkor a jelenlegi sebesség az aktivTabla értéke lesz
                    {
                        jelenlegiSebesseg = aktivTabla;
                    }
                    else if (bentVagyunk == true) // ha nincs aktív tábla, de bent vagyunk a településen, akkor a jelenlegi sebesség 50 km/h lesz
                    {
                        jelenlegiSebesseg = 50;
                    }
                    else // ha nincs aktív tábla és nem vagyunk bent a településen, akkor a jelenlegi sebesség 90 km/h lesz
                    {
                        jelenlegiSebesseg = 90;
                    }

                    if (jelenlegiSebesseg < minSebesseg) // ha kisebb mint az eddigi minimum, frissítjük
                    {
                        minSebesseg = jelenlegiSebesseg;
                    }
                }
            }

            eredmenyBox.Text = "3. feladat\n";
            eredmenyBox.Text += "Az első " + km + " km-en " + minSebesseg + " km/h volt a legalacsonyabb megengedett sebesség."; // kiírjuk a harmadik feladat szövegét, és a minimum sebesség értékét
        }

        private void Arany_Click(object sender, RoutedEventArgs e)
        {
            if (sorok.Count == 0) // ha még nincs beolvasva a fájl, akkor nem indul el semmi
            {
                MessageBox.Show("Előbb olvasd be a fájlt!");
                return;
            }

            int varosiMeter = 0; // összesített belterületi méterek
            int varosKezdet = 0; // az aktuális város kezdetének távolsága

            for (int i = 0; i < sorok.Count; i++)
            {
                string[] reszek = sorok[i].Split(' '); // szétvágjuk a sort szóközönél: [távolság, érték]
                int tavolsag = int.Parse(reszek[0]); // az első részben van a távolság, azt átalakítjuk számmá
                string masodikResz = reszek[1]; // az érték: szám, városnév, # ] vagy %

                int szam;
                bool szamE = int.TryParse(masodikResz, out szam); // megvizsgáljuk, hogy szám-e

                if (szamE == false && masodikResz != "#" && masodikResz != "]" && masodikResz != "%")
                {
                    varosKezdet = tavolsag; // városba értünk, megjegyezzük hol kezdődött
                }
                else if (masodikResz == "]")
                {
                    varosiMeter += tavolsag - varosKezdet; // városból kijöttünk, hozzáadjuk a hosszát
                }
            }

            double szazalek = (double)varosiMeter / osszHossz * 100; // (double) kell, különben egész osztás lenne

            eredmenyBox.Text = "4. feladat\n";
            eredmenyBox.Text += "Az út " + szazalek.ToString("F2") + " százaléka vezet településen belül."; // kiírjuk a negyedik feladat szövegét, és a településen belüli vezetés arányát százalékban, két tizedesjegyre formázva
        }

        private void VarosAdatok_Click(object sender, RoutedEventArgs e)
        {
            if (sorok.Count == 0) // ha még nincs beolvasva a fájl, akkor nem indul el semmi
            {
                MessageBox.Show("Előbb olvasd be a fájlt!");
                return;
            }

            if (varosBevitel.Text == "") // ha a városnév mező üres, akkor nem tudjuk megkeresni a város adatait
            {
                MessageBox.Show("Adj meg egy városnevet!");
                return;
            }

            string keresettVaros = varosBevitel.Text; // a keresett város neve
            bool bentVagyunk = false; // éppen a keresett városban vagyunk-e
            int tablaDb = 0; // városban a táblák száma
            int varosKezdet = 0; // városon áthaladó út kezdőértéke
            int varosHossz = 0; // a városon áthaladó út hossza
            bool megtalaltuk = false; // megtaláltuk-e a beírt várost a fájlban

            for (int i = 0; i < sorok.Count; i++)
            {
                string[] reszek = sorok[i].Split(' '); // szétvágjuk a sort szóközönél: [távolság, érték]
                int tavolsag = int.Parse(reszek[0]); // // az első részben van a távolság, azt átalakítjuk számmá
                string masodikResz = reszek[1]; // az érték: szám, városnév, # ] vagy %

                int szam;
                bool szamE = int.TryParse(masodikResz, out szam); // megnézzük, hogy szám-e

                if (masodikResz == keresettVaros) // megtaláltuk a város kezdetét
                {
                    bentVagyunk = true;
                    varosKezdet = tavolsag;
                    megtalaltuk = true;
                }
                else if (masodikResz == "]" && bentVagyunk == true) // a mi városunk véget ért
                {
                    varosHossz = tavolsag - varosKezdet;
                    bentVagyunk = false;
                }
                else if (szamE == true && bentVagyunk == true) // sebességtábla a városon belül
                {
                    tablaDb++;
                }
            }

            if (megtalaltuk == false) // ha nem találtuk meg a várost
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
            if (sorok.Count == 0) // ha még nincs beolvasva a fájl, akkor nem indul el semmi
            {
                MessageBox.Show("Előbb olvasd be a fájlt!");
                return;
            }

            if (szomszedBevitel.Text == "") // ha a városnév mező üres, akkor nem tudjuk megkeresni a várost, aminek a legközelebbi szomszédját keressük
            {
                MessageBox.Show("Adj meg egy városnevet!");
                return;
            }

            // Városok összegyűjtése
            List<Varos> varosok = new List<Varos>(); //az összes város neve, kezdete és vége
            Varos aktualis = null; // az éppen feldolgozás alatt lévő város

            for (int i = 0; i < sorok.Count; i++)
            {
                string[] reszek = sorok[i].Split(' '); // szétvágjuk a sort szóközönél: [távolság, érték]
                int tavolsag = int.Parse(reszek[0]); // az első részben van a távolság, azt átalakítjuk számmá
                string masodikResz = reszek[1]; // az érték: szám, városnév, # ] vagy %

                int szam;
                bool szamE = int.TryParse(masodikResz, out szam); // megnézzük, hogy szám-e

                if (szamE == false && masodikResz != "#" && masodikResz != "]" && masodikResz != "%")
                {
                    aktualis = new Varos();// új város kezdődött
                    aktualis.Nev = masodikResz;
                    aktualis.Kezdet = tavolsag;
                }
                else if (masodikResz == "]" && aktualis != null) // ha elhagytuk a várost
                {
                    aktualis.Veg = tavolsag;
                    varosok.Add(aktualis);// város lezárva, listába rakjuk
                    aktualis = null;
                }
            }

            // Keresett város indexének megkeresése
            string keresett = szomszedBevitel.Text; // az keresett város neve
            int index = -1; // a keresett város sorszáma a listában, -1 ha nem találtuk meg

            for (int i = 0; i < varosok.Count; i++)
            {
                if (varosok[i].Nev == keresett) // ha a varosok listában az i-edik város neve megegyezik a keresett város nevével, akkor megtaláltuk a keresett várost a listában
                {
                    index = i;
                }
            }

            if (index == -1) // ha a index változó értéke -1 maradt, akkor nem találtuk meg a keresett várost a varosok listában
            {
                eredmenyBox.Text = "Nincs ilyen nevű város!";
                return;
            }

            // Szomszédok távolságának kiszámítása
            string legkozelebbi = ""; // ide kerül a legközelebbi város neve
            int minTavolsag = int.MaxValue; // nagy számmal indítunk, hogy bármi kisebb legyen nála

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
