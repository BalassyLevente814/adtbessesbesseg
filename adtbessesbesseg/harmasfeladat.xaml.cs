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
            string[] fajlSorok = System.IO.File.ReadAllLines("ut.txt"); // beolvassuk a fájl összes sorát egy tömbbe

            osszHossz = int.Parse(fajlSorok[0]); // az első sorban van az út hossza, azt eltároljuk

            for (int i = 1; i < fajlSorok.Length; i++) // a második sortól kezdve beolvassuk a többi sort a listába
            {
                sorok.Add(fajlSorok[i]);
            }

            eredmenyBox.Text = "Beolvasva! Sorok száma: " + sorok.Count;
            eredmenyBox.Text += "\nÚt hossza: " + osszHossz + " méter";
        }
    }
}
