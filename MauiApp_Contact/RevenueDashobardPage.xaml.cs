using System.Net.Http.Json;
using System.Text.Json;

namespace MauiApp_Contact;

public partial class RevenueDashobardPage : ContentPage
{
	public RevenueDashobardPage()
	{
		InitializeComponent();
        NavigationPage.SetHasBackButton(this, false);
        DrawerView.CloseRequested += OnDrawerCloseRequested;
        LoadChartAsync();
    }

    private async void LoadChartAsync()
    {
        try
        {
            LoadingOverlay.IsVisible = true;

            var client = new HttpClient();
            var startDate = "2025-07-13";
            var endDate = "2025-07-20";
            var publist = "1,10000017,10000036";

            var tableResponse = await client.GetAsync(
           $"http://172.17.0.16:89/api/Revenue/GetRevenueReports/{startDate}/{endDate}/{publist}");

            var json = await tableResponse.Content.ReadAsStringAsync();

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var tableData = JsonSerializer.Deserialize<List<PieChartData>>(json, options);

            // Set to CollectionView
            tableView.ItemsSource = tableData;

            // 2. Encode data for chart.html
            var chartData = JsonSerializer.Serialize(tableData);
            var encodedData = Uri.EscapeDataString(JsonSerializer.Serialize(tableData));

            var url = $"file:///android_asset/chart.html?data={encodedData}";

#if WINDOWS
    url = $"ms-appx-web:///Resources/Raw/chart.html?data={encodedData}";
#endif

            chartWebView.Source = url;

        }
        catch (Exception ex) 
        {
            await DisplayAlert("Error", $"An error occurred: {ex.Message}", "OK");
        }
        finally
        {
            LoadingOverlay.IsVisible = false;
        }
    }

    bool isDrawerOpen = false;

    private async void OnDrawerCloseRequested(object sender, EventArgs e)
    {
        if (isDrawerOpen)
        {
            await DrawerView.TranslateTo(300, 0, 250, Easing.CubicOut);
            DrawerView.IsVisible = false;
            isDrawerOpen = false;
        }
    }

    private async void ToggleDrawer_Clicked(object sender, EventArgs e)
    {
        if (!isDrawerOpen)
        {
            DrawerView.IsVisible = true;
            await DrawerView.TranslateTo(0, 0, 250, Easing.CubicIn);
            isDrawerOpen = true;
        }
    }

}

public class PieChartData
{
    public DateTime publication_Date { get; set; }
    public decimal? exp { get; set; }
    public decimal? se { get; set; }
    public decimal? et { get; set; }
}