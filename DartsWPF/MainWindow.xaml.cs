using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Net.Http.Json;

namespace DartsWPF
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public String url = "https://darts.sulla.hu/darts";
        public HttpClient client = new HttpClient();

        public MainWindow()
        {
            InitializeComponent();
            LoadPlayers();
        }

        public async void LoadPlayers()
        {
            try
            {
                var data = await client.GetFromJsonAsync<List<Darts>>(url);
                dGrid.ItemsSource = data;
            }
            catch (OperationCanceledException ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void dGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (dGrid.SelectedItem is Darts)
            {
                Darts d = dGrid.SelectedItem as Darts;
                kep.Source = new BitmapImage(new Uri(d.image_url));
                nev.Content = d.name;
            }
        }
    }
}
