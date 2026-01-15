using System.Text.Json;
using System.Text;
using MauiApp_Billing.Class;
using System.Net.Http.Json;
using System.Windows.Input;
using System.Text.Json.Serialization;
namespace MauiApp_Billing;

public partial class AgencyPage : ContentPage
{
	private readonly AgencyData _agencyData;

	public AgencyPage()
	{
		InitializeComponent();

        _agencyData = new AgencyData();

        LoadAgencyTypeAsync();
    }
    
    private async Task LoadAgencyTypeAsync()
    {
        var agencyTypes = new List<AgencyType>
        {
            new AgencyType { Id = "A", DisplayName = "Accredited" },
            new AgencyType { Id = "N", DisplayName = "Non-Accredited" }
        };

        Agencytype.ItemsSource = agencyTypes;
        Agencytype.ItemDisplayBinding = new Binding("DisplayName");
    }

    private void OnAgencyTypeSelected(object sender, EventArgs e)
    {
        if (Agencytype.SelectedItem is AgencyType selected)
        {
            string selectedId = selected.Id;
            string selectedName = selected.DisplayName;
        }
    }

    private async void OnAddAgency(object sender, EventArgs e)
    {

        // Populate _agencyData from UI
        _agencyData.AgencyName = AgencyName.Text;
        if (Agencytype.SelectedItem is AgencyType selectedAgencyType)
        {
            _agencyData.AgencyType = selectedAgencyType.Id; // Save the Id
        }
        _agencyData.Address1 = Add1.Text;
        _agencyData.Address2 = Add2.Text;
        _agencyData.Address3 = Add3.Text;
        _agencyData.Address4 = Add4.Text;

        
        _agencyData.RecAddedBy = Preferences.Get("user_id", string.Empty);
        _agencyData.RecAddedDate = DateTime.Now;
        _agencyData.RecAddedTime = DateTime.Now;
        _agencyData.CExport = false;
        _agencyData.Rowguid = Guid.NewGuid(); // Make sure it's a real GUID

        using HttpClient client = new HttpClient();

        _agencyData.RecAddedBy = Preferences.Get("user_id", string.Empty);

        var masterJson = JsonSerializer.Serialize(_agencyData, new JsonSerializerOptions
        {
            PropertyNamingPolicy = null,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        });

        Console.WriteLine("MASTER JSON:\n" + masterJson);

        var content = new StringContent(masterJson, Encoding.UTF8, "application/json");
        var Response = await client.PostAsync("http://172.17.0.16:88/api/agency/addagency", content);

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
            await DisplayAlert("Error", "Invalid Agency response.", "OK");
            return;
        }

        await DisplayAlert("Success", "Agency inserted successfully!", "OK");
        AgencyName.Text = "";
        Add1.Text = "";
        Add2.Text = "";
        Add3.Text = "";
        Add4.Text = "";
        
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

    private async void OnClientClicked(object sender, EventArgs e)
    {
        Application.Current.MainPage = new NavigationPage(new ClientPage());
    }
}