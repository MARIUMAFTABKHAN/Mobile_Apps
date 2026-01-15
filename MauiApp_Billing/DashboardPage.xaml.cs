using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MauiApp_Billing;

public partial class DashboardPage : ContentPage
{
	public DashboardPage()
	{
		InitializeComponent();
        LoadChartAsync();

    }

    private async void LoadChartAsync()
    {
        var client = new HttpClient();
        var startDate = "2021-05-01";
        var endDate = "2021-05-05";

        var response = await client.GetFromJsonAsync<PieChartData>(
            $"http://172.17.0.16:88/api/Chart/GetPieChartDataTotal?startDate={startDate}&endDate={endDate}");

        var url = $"file:///android_asset/chart.html?express={response.Express}&sindhexpress={response.Sindh_Express}&exptribune={response.Express_Tribune}";

#if WINDOWS
        url = $"ms-appx-web:///Resources/Raw/chart.html?express={response.Express}&sindhexpress={response.Sindh_Express}&exptribune={response.Express_Tribune}";
#endif

        chartWebView.Source = url;

        // 2. Load table data
        var tableResponse = await client.GetAsync($"http://172.17.0.16:88/api/Chart/GetPieChartData?startDate={startDate}&endDate={endDate}");
        var json = await tableResponse.Content.ReadAsStringAsync();

        var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
        var tableData = JsonSerializer.Deserialize<List<PieChartData>>(json, options);

        tableView.ItemsSource = tableData;

    }

    private async void OnVerificationClicked(object sender, EventArgs e)
    {
        Application.Current.MainPage = new NavigationPage(new AdVerificationPage());

        //await Navigation.PushAsync(new AdVerificationPage());
    }
    private void ToggleNavbar_Clicked(object sender, EventArgs e)
    {
        RightNavbar.IsVisible = !RightNavbar.IsVisible;
    }
    private async void OnClientClicked(object sender, EventArgs e)
    {
        Application.Current.MainPage = new NavigationPage(new ClientPage());
    }

    private async void OnAdClicked(object sender, EventArgs e)
    {
        Application.Current.MainPage = new NavigationPage(new AdBooking());
    }
    private async void OnAgencyClicked(object sender, EventArgs e)
    {
        Application.Current.MainPage = new NavigationPage(new AgencyPage());
    }
}

    public class PieChartData
    {
        public DateTime Insert_Date { get; set; }
        public decimal Express { get; set; }
        public decimal Sindh_Express { get; set; }
        public decimal Express_Tribune { get; set; }
    }
