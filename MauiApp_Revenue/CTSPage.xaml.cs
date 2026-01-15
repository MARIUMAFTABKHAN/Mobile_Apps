using System.Net.Http.Json;
using System.Text.Json;
namespace MauiApp_Revenue;

public partial class CTSPage : ContentPage
{
	public CTSPage()
	{
		InitializeComponent();
        LoadCTS();

    }
    private async void LoadCTS()
    {
        var client = new HttpClient();

        try
        {
            var tableResponse = await client.GetAsync("http://172.17.0.16:85/api/cts/getcts");

            if (!tableResponse.IsSuccessStatusCode)
            {
                var errorContent = await tableResponse.Content.ReadAsStringAsync();
                await DisplayAlert("Server Error", $"Status: {tableResponse.StatusCode}\nResponse: {errorContent}", "OK");
                return;
            }

            var json = await tableResponse.Content.ReadAsStringAsync();

            if (string.IsNullOrWhiteSpace(json))
            {
                await DisplayAlert("Empty Response", "Server returned no data.", "OK");
                return;
            }

            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var tableData = JsonSerializer.Deserialize<List<ctsData>>(json, options);

            tableView.ItemsSource = tableData;
            // Calculate totals
            var totalExp = tableData.Sum(x => x.exp);
            var totalET = tableData.Sum(x => x.et);
            var totalSE = tableData.Sum(x => x.se);

            // Load chart HTML
            string html = $@"
                            <!DOCTYPE html>
                            <html>
                            <head>
                                <script src='https://code.jscharting.com/latest/jscharting.js'></script>
                            </head>
                            <body style='margin:0;padding:0;'>
                                <div id='chartDiv' style='width:100%; height:200%; max-height:350px;'></div>
                                <script>
                                    const chart = new JSC.Chart('chartDiv', {{
                                        type: 'column',
                                        title_label_text: 'Total Revenue Summary',
                                        yAxis_label_text: 'Revenue',
                                        legend_visible: false,
                                        series: [{{
                                            points: [
                                                {{ name: 'Express', y: {totalExp}, color: 'LightGray' }},
                                                {{ name: 'Exp Tribune', y: {totalET}, color: 'CornflowerBlue' }},
                                                {{ name: 'Sindh Exp', y: {totalSE}, color: 'PaleVioletRed' }}
                                            ]
                                        }}]
                                    }});
                                </script>
                            </body>
                            </html>";

            // Load into WebView
            chartWebView.Source = new HtmlWebViewSource { Html = html };
        }
        catch (Exception ex)
        {
            await DisplayAlert("Exception", ex.Message, "OK");
        }

    }
    private void ToggleNavbar_Clicked(object sender, EventArgs e)
    {
        RightNavbar.IsVisible = !RightNavbar.IsVisible;
    }
    private async void OnBillingClicked(object sender, EventArgs e)
    {
        Application.Current.MainPage = new NavigationPage(new BillingPage());
    }
    private async void OncontactClicked(object sender, EventArgs e)
    {
        Application.Current.MainPage = new NavigationPage(new ContactPage());
    }
}

public class ctsData
{
    public DateTime publicationDate { get; set; }
    public decimal exp { get; set; }
    public decimal et { get; set; }
    public decimal se { get; set; }
    public bool flagtype { get; set; }
}