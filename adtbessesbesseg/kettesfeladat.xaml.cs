using System;
using System.Collections.Generic;
using System.Data;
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
    /// Interaction logic for kettesfeladat.xaml
    /// </summary>
    public partial class kettesfeladat : Window
    {
        Adatbazis db;
        public kettesfeladat()
        {
            InitializeComponent();
            db = new Adatbazis("server=localhost;database=forum;user=root;password=;");
        }

        private void Gomb_Click(object sender, RoutedEventArgs e)
        {
            string sql = "";

            if (sender == btn2)
                sql = "SELECT h.megnevezes, f.veznev, f.utonev, f.email FROM hirfolyam h JOIN felhasznalo f ON h.moderator = f.id;";
            else if (sender == btn3)
                sql = "SELECT tartalom FROM uzenet WHERE tartalom LIKE '%bike%' OR tartalom LIKE '%bicikli%';";
            else if (sender == btn4)
                sql = "SELECT veznev, utonev FROM felhasznalo GROUP BY veznev, utonev HAVING COUNT(*) > 1 ORDER BY veznev, utonev;";
            else if (sender == btn5)
                sql = "SELECT h.megnevezes, COUNT(u.id) AS db FROM hirfolyam h LEFT JOIN uzenet u ON h.id = u.h_id GROUP BY h.megnevezes ORDER BY db DESC;";
            else if (sender == btn6)
                sql = "SELECT f.veznev, f.utonev, u.tartalom, u.kuldido FROM felhasznalo f JOIN uzenet u ON f.id = u.f_id JOIN hirfolyam h ON u.tartalom LIKE CONCAT('%', h.megnevezes, '%');";
            else if (sender == btn7)
                sql = "SELECT COUNT(DISTINCT f_id) FROM uzenet;";
            else if (sender == btn8)
                sql = "SELECT veznev, utonev FROM felhasznalo WHERE utolso < '2010-01-01' AND id NOT IN (SELECT f_id FROM uzenet);";
            else if (sender == btn9)
                sql = "SELECT f.veznev, f.utonev, COUNT(u.id) FROM felhasznalo f JOIN uzenet u ON f.id = u.f_id JOIN hirfolyam h ON u.h_id = h.id WHERE h.megnevezes = 'e-bike' AND u.kuldido BETWEEN '12:00:00' AND '16:00:00' GROUP BY f.veznev, f.utonev;";
            else if (sender == btn10)
                sql = "SELECT MAX(kuldido) FROM uzenet WHERE f_id = (SELECT f_id FROM uzenet ORDER BY kuldido LIMIT 1);";

            if (sql != "")
            {
                try
                {
                    DataTable dt = db.Lekerdez(sql);
                    tabla.ItemsSource = dt.DefaultView;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Hiba: " + ex.Message);
                }
            }
        }
    }
}
