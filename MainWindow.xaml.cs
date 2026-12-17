using System.Diagnostics.Eventing.Reader;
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

namespace pizza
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
        private void hozzadas(object sender, RoutedEventArgs e)
        {
            String tetel = " ";
            if (m27.IsChecked == true) 
                tetel += "27cm-es pizza, ";
            else if (m32.IsChecked == true) 
                tetel += "32cm-es pizza, ";
            else if (m50.IsChecked == true) 
                tetel += "50cm-es pizza, ";
            else
                tetel += "Nincs meret kiválasztva, ";
            pizzák.add(new Pizza(tetel));

            DataGrid.ItemsSource = pizzák;
            DataGrid.ItemsSource.refresh();

        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}