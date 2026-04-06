using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace adtbessesbesseg
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        

        private void Harmasfeladat_click(object sender, RoutedEventArgs e)
        {
            harmasfeladat hf = new harmasfeladat();
            hf.Show();
            this.Close();
        }

        private void kettesfeladat_click(object sender, RoutedEventArgs e)
        {
            kettesfeladat kf = new kettesfeladat();
            kf.Show();
            this.Close();
        }
    }
}