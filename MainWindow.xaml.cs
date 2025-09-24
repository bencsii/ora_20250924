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

namespace ora_20250924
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

        private void btn_eredmeny_Click(object sender, RoutedEventArgs e)
        {
            string szin = "";
            if (rb_Red.IsChecked == true)
            {
                szin = "Piros";
            }
            else if (rb_Blue.IsChecked == true)
            {
                szin = "Kék";
            }
            else if (rb_Green.IsChecked == true)
            {
                szin = "Zöld";
            }
            else
            {
                szin = "Nincs kiválasztva szín!";
            }

            string hobbik = "";

            if (cb_reading.IsChecked == true)
            {
                hobbik += "Olvasas";
            }
            if (cb_sport.IsChecked == true)
            {
                hobbik += "Sportolas";
            }

            if (cb_zene.IsChecked == true)
            {
                hobbik += "zene";
            }

            if (string.IsNullOrWhiteSpace(hobbik))
            {
                hobbik = "Nincs kiválasztva hobbi!";

            }
			tb_eredmeny.Text = $"A kivalasztott szin: {szin} \n A kivalasztott hobbi: {hobbik}";
		}
	}
}