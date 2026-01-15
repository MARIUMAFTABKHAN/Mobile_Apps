using System.Text.Json;
using System.Text;
using MauiApp_Billing.Class;
using System.Net.Http.Json;
using System.Windows.Input;
using System.Text.Json.Serialization;

namespace MauiApp_Billing;

public partial class ClientPage : ContentPage
{
    private readonly ClientData _clientData;

    public ClientPage()
	{
		InitializeComponent();
        _clientData = new ClientData();

        InitAsync(); // fire-and-forget async
    }
    private async void InitAsync()
    {
        await LoadMainListAsync();

        if (_clientData.MainCategory.HasValue)
        {
            await LoadSubListAsync(_clientData.MainCategory.Value);
        }
    }

    private void ToggleNavbar_Clicked(object sender, EventArgs e)
    {
        RightNavbar.IsVisible = !RightNavbar.IsVisible;
    }
    private async void OnVerificationClicked(object sender, EventArgs e)
    {
        Application.Current.MainPage = new NavigationPage(new AdVerificationPage());
    }
    
    private async void OnAdBookingClicked(object sender, EventArgs e)
    {
        Application.Current.MainPage = new NavigationPage(new AdBooking());
    }

    private async void OnDashClicked(object sender, EventArgs e)
    {
        Application.Current.MainPage = new NavigationPage(new DashboardPage());
    }

    private async void OnAgencyClicked(object sender, EventArgs e)
    {
        Application.Current.MainPage = new NavigationPage(new AgencyPage());
    }

    private async Task LoadMainListAsync()
    {
        try
        {
            HttpClient client = new HttpClient();
            var response = await client.GetAsync("http://172.17.0.16:88/GetMainCat");

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var groups = JsonSerializer.Deserialize<List<MainCategory>>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                if (groups != null)
                {
                    MainCat.ItemsSource = groups;
                    MainCat.ItemDisplayBinding = new Binding("CategoryTitle");

                    //Select first item
                    if (groups.Count > 0)
                        MainCat.SelectedIndex = 0;
                        MainCat_SelectedIndexChanged(MainCat, EventArgs.Empty); // trigger manually
                }

            }
            else
            {
                await DisplayAlert("Error", "Failed to load maincat from API.", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Exception", ex.Message, "OK");
        }
    }

    private async Task LoadSubListAsync(int mainid)
    {
        try
        {
            HttpClient client = new HttpClient();
            var response = await client.GetAsync($"http://172.17.0.16:88/GetSubCatbymaincatid?mainCategoryId={mainid}");

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var groups = JsonSerializer.Deserialize<List<SubCategories>>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                if (groups != null)
                {
                    SubCat.ItemsSource = groups;
                    SubCat.ItemDisplayBinding = new Binding("CategoryTitle");

                    //Select first item
                    if (groups.Count > 0)
                        SubCat.SelectedIndex = 0;
                }

            }
            else
            {
                await DisplayAlert("Error", "Failed to load subcat from API.", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Exception", ex.Message, "OK");
        }
    }

    private async void MainCat_SelectedIndexChanged(object sender, EventArgs e)
    {
        if (MainCat.SelectedItem is MainCategory selectedCategory)
        {
            _clientData.MainCategory = selectedCategory.Id;

            // Load subcategories for selected main category
            await LoadSubListAsync(selectedCategory.Id);
        }
    }

    private async void OnAddClient(object sender, EventArgs e)
    {

        // Populate _clientData from UI
        _clientData.ClientName = ClientName.Text;
        _clientData.AddressLine1 = Add1.Text;
        _clientData.AddressLine2 = Add2.Text;
        _clientData.AddressLine3 = Add3.Text;
        _clientData.AddressLine4 = Add4.Text;

        if (MainCat.SelectedItem is MainCategory selectedMainCat)
            _clientData.MainCategory = selectedMainCat.Id;

        if (SubCat.SelectedItem is SubCategories selectedSubCat)
            _clientData.SubCategory = selectedSubCat.Id;

        _clientData.RecAddedBy = Preferences.Get("user_id", string.Empty);
        _clientData.RecAddedDate = DateTime.Now;
        _clientData.RecAddedTime = DateTime.Now;
        _clientData.CExport = false;
        _clientData.Rowguid = Guid.NewGuid(); // Make sure it's a real GUID

        using HttpClient client = new HttpClient();

        _clientData.RecAddedBy = Preferences.Get("user_id", string.Empty);

        var masterJson = JsonSerializer.Serialize(_clientData, new JsonSerializerOptions
        {
            PropertyNamingPolicy = null,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        });

        Console.WriteLine("MASTER JSON:\n" + masterJson);

        var content = new StringContent(masterJson, Encoding.UTF8, "application/json");
        var Response = await client.PostAsync("http://172.17.0.16:88/api/Client/addclient", content);

        var ResponseContent = await Response.Content.ReadAsStringAsync();
        Console.WriteLine("RESPONSE:\n" + ResponseContent);

        if (!Response.IsSuccessStatusCode)
        {
            await DisplayAlert("Error", $"Failed to insert Client record.\n{ResponseContent}", "OK");
            return;
        }

        var clientResponse = JsonSerializer.Deserialize<ClientResponse>(ResponseContent, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        if (clientResponse == null || !clientResponse.Success)
        {
            await DisplayAlert("Error", "Invalid client response.", "OK");
            return;
        }

        await DisplayAlert("Success", "Client inserted successfully!", "OK");
        ClientName.Text = "";
        Add1.Text = "";
        Add2.Text = "";
        Add3.Text = "";
        Add4.Text = "";
        MainCat.SelectedIndex =0;
        MainCat_SelectedIndexChanged(MainCat, EventArgs.Empty); // trigger manually

    }
}