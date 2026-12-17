using System.Printing;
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

namespace WpfApp9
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

        public class Pizza
        {
            public string Pizzaadatai { get; set; }
            public int Ár { get; set; }

            public Pizza(string pizzaadata, int ar)
            {
                Pizzaadatai = pizzaadata;
                this.Ár = ar;
            }
        }

        public List<Pizza> pizzak = new List<Pizza>();

        private void hozzaad(object sender, RoutedEventArgs e)
        {
            string tetel = "";
            int ar = 0;

            if (m27.IsChecked == true)
            {
                tetel += "27cm-es pizza";
                ar += 2000;
            }
            else if (m32.IsChecked == true)
            {
                tetel += "32cm-es pizza";
                ar += 3000;
            }
            else if (m50.IsChecked == true)
            {
                tetel += "50cm-es pizza";
                ar += 5000;
            }
            else
            {
                tetel += "Nincs méret kiválasztva";
            }

            tetel += " " + Alap.Text + " alap, ";

            if (sajt.IsChecked == true)
            {
                tetel += "extra sajttal, ";
                ar += 300;
            }
            if (szalami.IsChecked == true)
            {
                tetel += "szalámival, ";
                ar += 300;
            }
            if (gomba.IsChecked == true)
            {
                tetel += "gombával, ";
                ar += 300;
            }
            if (PullP.IsChecked == true)
            {
                tetel += "Pulled porkkal, ";
                ar += 600;
            }
            if (Hagyma.IsChecked == true)
            {
                tetel += "Hagymával, ";
                ar += 200;
            }
            if (Tonhal.IsChecked == true)
            {
                tetel += "Tonhallal, ";
                ar += 500;
            }
            if (Ananász.IsChecked == true)
            {
                tetel += "Ananásszal, ";
                ar += 1000;
            }
            if (MezCS.IsChecked == true)
            {
                tetel += "Mézes csirkével, ";
                ar += 850;
            }


            pizzak.Add(new Pizza(tetel, ar));
            kosar.ItemsSource = pizzak;
            kosar.Items.Refresh();
        }

        private void rendelesLead(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Rendelés leadva!");
            pizzak.Clear();
            kosar.Items.Refresh();
        }

        private void pizzaTorles(object sender, RoutedEventArgs e)
        {
            if (kosar.SelectedItem != null)
            {
                pizzak.Remove((Pizza)kosar.SelectedItem);
                kosar.Items.Refresh();
            }
        }

        private void megse(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Rendelés törölve!");
            pizzak.Clear();
            kosar.Items.Refresh();
        }

        private void osszesen(object sender, RoutedEventArgs e)
        {
            int vegosszeg = 0;
            foreach (var item in pizzak)
            {
                vegosszeg += item.Ár;
            }
            MessageBox.Show("Fizetendő: " + vegosszeg + " Ft");
        }
    }
}