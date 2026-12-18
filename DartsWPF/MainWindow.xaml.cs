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
                dGrid.Items.Refresh();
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
                try
                {
                    Darts d = dGrid.SelectedItem as Darts;
                    kep.Source = new BitmapImage(new Uri(d.image_url));
                    nev.Content = d.name;
                }
                catch (UriFormatException ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private async void uj(object sender, RoutedEventArgs e)
        {
            Darts ujJatekos = new Darts(-1, "Kismadár", "1992-01-12", 1481, "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQrPJBgz-_SkbCfyMGKPHJZVvI5aRV_NOrLHtaKTrNFbg&s", "https://encrypted-tbn0.gstatic.com/images?q=tbn:ANd9GcQrPJBgz-_SkbCfyMGKPHJZVvI5aRV_NOrLHtaKTrNFbg&s");
            var r = await client.PostAsJsonAsync(url, ujJatekos);
            LoadPlayers();
        }

        private async void torles(object sender, RoutedEventArgs e)
        {
            if (dGrid.SelectedItem is Darts)
            {
                try
                {
                    Darts d = dGrid.SelectedItem as Darts;
                    var r = await client.DeleteAsync(url + $"/{d.id}");
                    LoadPlayers();
                }
                catch (UriFormatException ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private async void modosit(object sender, RoutedEventArgs e)
        {
            if (dGrid.SelectedItem is Darts)
            {
                try
                {
                    Darts d = dGrid.SelectedItem as Darts;
                    var r = await client.PutAsJsonAsync(url + $"/{d.id}", d);
                }
                catch (UriFormatException ex)
                {
                    MessageBox.Show(ex.Message);
                }
                LoadPlayers();
            }
        }

        private void frissit(object sender, RoutedEventArgs e)
        {
            LoadPlayers();
        }
    }
}
