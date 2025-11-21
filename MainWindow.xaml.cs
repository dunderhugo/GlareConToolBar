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
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;
using GlareConToolBar.Models;

namespace GlareConToolBar
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
		private static readonly HttpClient client = new HttpClient();
		private const string apiUrl = "http://127.0.0.1:8080";
		public MainWindow()
        {
            InitializeComponent();
        }

		private async void GetLights()
		{
			// NYI
			try
			{
				string url = apiUrl + "/get-lights";
				HttpResponseMessage response = await client.GetAsync(url);
				if (response.IsSuccessStatusCode)
				{
					string responseBody = await response.Content.ReadAsStringAsync();
				}
				else
				{
					MessageBox.Show($"Error: {response.StatusCode}");
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Connection failed: {ex.Message}");
			}


		}

		private async void Button_Click_BlueHero(object sender, RoutedEventArgs e)
		{
			try
			{
				var myData = new
				{
					UserId = 1,
					Message = "Hello from WPF!",
					Timestamp = DateTime.Now
				};

				string jsonString = JsonSerializer.Serialize(myData);

				var content = new StringContent(jsonString, Encoding.UTF8, "application/json");

				string url = apiUrl + "/test-blue";
				HttpResponseMessage response = await client.PostAsync(url, content);

				if (response.IsSuccessStatusCode)
				{
					string responseBody = await response.Content.ReadAsStringAsync();
				}
				else
				{
					MessageBox.Show($"Error: {response.StatusCode}");
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Connection failed: {ex.Message}");
			}

		}
		private async void Button_Click_RedHero(object sender, RoutedEventArgs e)
		{
			try
			{
				var myData = new
				{
					UserId = 1,
					Message = "Hello from WPF!",
					Timestamp = DateTime.Now
				};

				string jsonString = JsonSerializer.Serialize(myData);

				var content = new StringContent(jsonString, Encoding.UTF8, "application/json");

				string url = "http://127.0.0.1:8080/test-red";
				HttpResponseMessage response = await client.PostAsync(url, content);

				if (response.IsSuccessStatusCode)
				{
					string responseBody = await response.Content.ReadAsStringAsync();
				}
				else
				{
					MessageBox.Show($"Error: {response.StatusCode}");
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show($"Connection failed: {ex.Message}");
			}

		}
	}
}