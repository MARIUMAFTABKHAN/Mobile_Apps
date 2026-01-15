using System.Text.Json;
using System.Text;
using MauiApp_Billing.Class;
using System.Net.Http.Json;
using System.Windows.Input;
//using Android.Icu.Text;

namespace MauiApp_Billing;

public partial class AdBooking : ContentPage
{
    //Preferences.Get("userId", string.Empty)
    public ICommand ClientTapCommand { get; }

    public AdBooking()
    {
        InitializeComponent();
        LoadCityListAsync();
        LoadPubListAsync();
        LoadSubCatListAsync();
        LoadCMValues();
        LoadcolValues();
        LoadColorOptions();
        LoadMaterialOptions();
    }

    private async void LoadCityListAsync()
    {
        try
        {
            HttpClient client = new HttpClient();
            var response = await client.GetAsync("http://172.17.0.16:88/station");

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var groups = JsonSerializer.Deserialize<List<GroupCompany>>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                if (groups != null)
                {
                    BaseStation.ItemsSource = groups;
                    BaseStation.ItemDisplayBinding = new Binding("GroupCompName");

                    //Select first item
                    if (groups.Count > 0)
                        BaseStation.SelectedIndex = 0;
                }

            }
            else
            {
                await DisplayAlert("Error", "Failed to load cities from API.", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Exception", ex.Message, "OK");
        }
    }

    private async void LoadPubListAsync()
    {
        try
        {
            HttpClient client = new HttpClient();
            var response = await client.GetAsync("http://172.17.0.16:88/pub");

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var pubs = JsonSerializer.Deserialize<List<Publications>>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                if (pubs != null)
                {
                    Pub.ItemsSource = pubs;
                    Pub.ItemDisplayBinding = new Binding("PubAbreviation");

                    //Select first item
                    if (pubs.Count > 0)
                        Pub.SelectedIndex = 0;
                }

            }
            else
            {
                await DisplayAlert("Error", "Failed to load cities from API.", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Exception", ex.Message, "OK");
        }
    }

    private async void LoadSubCatListAsync()
    {
        try
        {
            HttpClient client = new HttpClient();
            var response = await client.GetAsync("http://172.17.0.16:88/getsubcategories");

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var subcats = JsonSerializer.Deserialize<List<SubCategories>>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                if (subcats != null)
                {
                    Subcat.ItemsSource = subcats;
                    Subcat.ItemDisplayBinding = new Binding("CategoryTitle");

                    //Select first item
                    if (subcats.Count > 0)
                        Subcat.SelectedIndex = 0;
                }

            }
            else
            {
                await DisplayAlert("Error", "Failed to load cities from API.", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Exception", ex.Message, "OK");
        }
    }

    private async void OnClientTextChanged(object sender, TextChangedEventArgs e)
    {
        var query = e.NewTextValue;

        if (string.IsNullOrWhiteSpace(query) || query.Length < 4)
        {
            ClientSuggestions.IsVisible = false;
            return;
        }

        try
        {
            using var httpClient = new HttpClient();
            var url = $"http://172.17.0.16:88/api/client/searchclient?name={query}";
            Console.WriteLine($"Calling API: {url}");

            var response = await httpClient.GetAsync(url);

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var clients = JsonSerializer.Deserialize<List<Client>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                ClientSuggestions.ItemsSource = clients;
                ClientSuggestions.IsVisible = clients != null && clients.Count > 0;
            }
            else
            {
                ClientSuggestions.IsVisible = false;
            }

        }
        catch (Exception ex)
        {
            Console.WriteLine($"API error: {ex.Message}");
            await DisplayAlert("Error", "Could not fetch client list. " + ex.Message, "OK");
            ClientSuggestions.IsVisible = false;
        }
    }

    private void ClientEntry_SearchButtonPressed(object sender, EventArgs e)
    {

    }

    private Client _selectedClient;

    private void ClientSuggestions_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Client selectedClient)
        {
            ClientEntry.Text = selectedClient.ClientName;
            _selectedClient = selectedClient;
            ClientSuggestions.IsVisible = false;
            ClientSuggestions.SelectedItem = null;
        }
    }

    private async void OnAgencyTextChanged(object sender, TextChangedEventArgs e)
    {
        var query = e.NewTextValue;

        if (string.IsNullOrWhiteSpace(query) || query.Length < 4)
        {
            AgencySuggestions.IsVisible = false;
            return;
        }

        try
        {
            using var httpClient = new HttpClient();
            var url = $"http://172.17.0.16:88/api/agency/searchagency?name={query}";
            var response = await httpClient.GetAsync(url);

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var agencies = JsonSerializer.Deserialize<List<Agency>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                AgencySuggestions.ItemsSource = agencies;
                AgencySuggestions.IsVisible = agencies != null && agencies.Count > 0;
            }
            else
            {
                AgencySuggestions.IsVisible = false;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("Agency API error: " + ex.Message);
            AgencySuggestions.IsVisible = false;
        }

    }

    private void AgencySearchBar_SearchButtonPressed(object sender, EventArgs e)
    {
        // Optional: trigger search manually if you want to allow "Enter" behavior.
    }

    private Agency _selectedAgency;

    private void AgencySuggestions_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Agency selectedAgency)
        {
            AgencyEntry.Text = selectedAgency.AgencyName;
            _selectedAgency = selectedAgency;
            AgencySuggestions.IsVisible = false;
            AgencySuggestions.SelectedItem = null;
        }
    }

    private void LoadCMValues()
    {
        var cmValues = Enumerable.Range(1, 54).Select(i => i.ToString()).ToList();
        //cmValues.Insert(0, "Select CM"); // Add placeholder
        ddlCM.ItemsSource = cmValues;
        ddlCM.SelectedIndex = 0; // Show first value by default
    }
    private void LoadcolValues()
    {
        var colValues = Enumerable.Range(1, 8).Select(i => i.ToString()).ToList();
        //colValues.Insert(0, "Select COL"); // Add placeholder
        ddlcol.ItemsSource = colValues;
        ddlcol.SelectedIndex = 0; // Show first value by default
    }

    private void LoadColorOptions()
    {
        var coloropt = new List<ColorOption>
        {
            new ColorOption { Id = "C", Name = "4Color" },
            new ColorOption { Id = "S", Name = "Spot" },
            new ColorOption { Id = "B", Name = "B&W" }
        };

        ddlcolor.ItemsSource = coloropt;
        ddlcolor.ItemDisplayBinding = new Binding("Name");
        ddlcolor.SelectedIndex = 0; // This selects "4Color" by default
    }
    private void LoadMaterialOptions()
    {
        var matopt = new List<MaterialOption>
        {
            new MaterialOption { Id = "S", Name = "Art Work" },
            new MaterialOption { Id = "F", Name = "Film" },
            new MaterialOption { Id = "T", Name = "Text" },
            new MaterialOption { Id = "W", Name = "Fallow" },
            new MaterialOption { Id = "O", Name = "AsOn" }
        };

        ddlmaterial.ItemsSource = matopt;
        ddlmaterial.ItemDisplayBinding = new Binding("Name");
        ddlmaterial.SelectedIndex = 0; // This selects "Art Work" by default

        ddlmaterial.SelectedIndexChanged += Ddlmaterial_SelectedIndexChanged;

    }

    private void Ddlmaterial_SelectedIndexChanged(object sender, EventArgs e)
    {
        var selectedMaterial = ddlmaterial.SelectedItem as MaterialOption;

        if (selectedMaterial != null && selectedMaterial.Id == "O") // "O" stands for "AsOn"
        {
            AsonDatePicker.IsVisible = true;
        }
        else
        {
            AsonDatePicker.IsVisible = false;
        }
    }


    private async void OnDetailClicked(object sender, EventArgs e)
    {
        if (Pub.SelectedItem is not Publications selectedPub)
        {
            await DisplayAlert("Missing", "Please select a publication first.", "OK");
            return;
        }
        var selectedMaterial = ddlmaterial.SelectedItem as MaterialOption;

        //Apply RO + IsConfirmed logic
        string roText = RO.Text?.Trim();
        bool isChecked = IsConfirmedCheckBox.IsChecked;
        bool roIsNumeric = int.TryParse(roText, out int roNumber);

        if (roIsNumeric && roNumber > 0)
        {
            IsConfirmedCheckBox.IsChecked = true;
        }
        else if (isChecked && (string.IsNullOrWhiteSpace(roText) || roNumber == 0))
        {
            IsConfirmedCheckBox.IsChecked = true;
            RO.Text = "Waiting";
        }

        var bookingData = new AdBookingData
        {
            BookingDate = BookingDatePicker.Date,
            PublicationId = selectedPub.Id,
            //PublicationName = selectedPub.PubAbreviation,
            UserId =  Preferences.Get("user_id", string.Empty),
            SubCategoryId = (Subcat.SelectedItem as SubCategories)?.Id ?? 0,
            ClientId = _selectedClient?.Id ?? 0,
           // ClientName = _selectedClient?.ClientName ?? "",
            AgencyId = _selectedAgency?.Id ?? 0,
           // AgencyName = _selectedAgency?.AgencyName ?? "",
            Ro = RO.Text,
            Cm = byte.Parse(ddlCM.SelectedItem?.ToString() ?? "0"),
            Col = byte.Parse(ddlcol.SelectedItem?.ToString() ?? "0"),
            Caption = Caption.Text,
            Color = (ddlcolor.SelectedItem as ColorOption)?.Id ?? "",
            Material = (ddlmaterial.SelectedItem as MaterialOption)?.Id ?? "",
            AsOnDate = (selectedMaterial?.Id == "O") ? AsonDatePicker.Date : null,
            Remarks = RemarksEditor.Text,
            GroupCompBaseStation = (BaseStation.SelectedItem as GroupCompany)?.GroupCompId ?? 0,
            DummyGeneration = false,
            RecAddedBy = Preferences.Get("user_id", string.Empty),
            RecAddedDateTime = DateTime.Now,
            RecEditedBy = "",
            WindowsId = DeviceInfo.Platform.ToString(),
            SystemName = DeviceInfo.Name,
            Rowguid = Guid.NewGuid(),
            GenerationDateTime = DateTime.Now,
            DummyGenerationDetailId = 0,
            IsWebBooking = true,
            IsConfirm = IsConfirmedCheckBox.IsChecked,
            IsCancelled = false
        };

        await Navigation.PushModalAsync(new AdBookiingDetail(bookingData));


        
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

    private async void OnDashClicked(object sender, EventArgs e)
    {
        Application.Current.MainPage = new NavigationPage(new DashboardPage());
    }
    private async void OnAgencyClicked(object sender, EventArgs e)
    {
        Application.Current.MainPage = new NavigationPage(new AgencyPage());
    }
}

