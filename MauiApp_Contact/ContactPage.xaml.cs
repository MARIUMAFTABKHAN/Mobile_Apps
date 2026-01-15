using MauiApp_Contact;
using MauiApp_Contact.Class;
using System.ComponentModel;
using System.Text.Json;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using Microsoft.Maui.Devices.Sensors;
using System.Text.Json.Serialization;

namespace MauiApp_Contact;

public partial class ContactPage : ContentPage
{
	public ContactPage()
	{
		InitializeComponent();

        NavigationPage.SetHasBackButton(this, false);
        BindingContext = this;
        DrawerView.CloseRequested += OnDrawerCloseRequested;
        LoadMaincatListAsync();
        VisitTime.PropertyChanged += VisitTime_PropertyChanged;
        NextVisitTime.PropertyChanged += VisitTime_PropertyChanged;
    }

    private async void LoadMaincatListAsync()
    {
        try
        {
            HttpClient client = new HttpClient();
            var response = await client.GetAsync("http://172.17.0.16:89/GetMainCat");

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var maincats = JsonSerializer.Deserialize<List<MainCat>>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                if (maincats != null)
                {
                    MainCat.ItemsSource = maincats;
                    MainCat.ItemDisplayBinding = new Binding("CategoryTitle");

                    //Select first item
                    if (maincats.Count > 0)
                        MainCat.SelectedIndex = 0;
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

    private async void LoadSubcatListAsync(int maincatId)
    {
        try
        {
            HttpClient client = new HttpClient();
            var response = await client.GetAsync($"http://172.17.0.16:89/GetSubCatbymaincatid?mainCategoryId={maincatId}");

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var subcats = JsonSerializer.Deserialize<List<SubCat>>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                if (subcats != null)
                {
                    SubCat.ItemsSource = subcats;
                    SubCat.ItemDisplayBinding = new Binding("CategoryTitle");

                    //Select first item
                    if (subcats.Count > 0)
                        SubCat.SelectedIndex = 0;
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

    private void MainCat_SelectedIndexChanged(object sender, EventArgs e)
    {
        var selectedMainCat = MainCat.SelectedItem as MainCat;
        if (selectedMainCat != null)
        {
            int maincatId = selectedMainCat.Id;
            LoadSubcatListAsync(maincatId); // Load SubCat based on selected main category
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
            var url = $"http://172.17.0.16:89/api/client/searchclient?name={query}";
            Console.WriteLine($"Calling API: {url}");

            var response = await httpClient.GetAsync(url);

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"JSON Response: {json}");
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
            var url = $"http://172.17.0.16:89/api/agency/searchagency?name={query}";
            Console.WriteLine($"Calling API: {url}");

            var response = await httpClient.GetAsync(url);

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var agencys = JsonSerializer.Deserialize<List<Agency>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                AgencySuggestions.ItemsSource = agencys;
                AgencySuggestions.IsVisible = agencys != null && agencys.Count > 0;
            }
            else
            {
                AgencySuggestions.IsVisible = false;
            }

        }
        catch (Exception ex)
        {
            Console.WriteLine($"API error: {ex.Message}");
            await DisplayAlert("Error", "Could not fetch client list. " + ex.Message, "OK");
            AgencySuggestions.IsVisible = false;
        }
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

    private async void OnBrandTextChanged(object sender, TextChangedEventArgs e)
    {
        var query = e.NewTextValue;

        if (string.IsNullOrWhiteSpace(query) || query.Length < 4)
        {
            BrandSuggestions.IsVisible = false;
            return;
        }

        try
        {
            using var httpClient = new HttpClient();
            var url = $"http://172.17.0.16:89/api/brand/searchbrand?name={query}";
            Console.WriteLine($"Calling API: {url}");

            var response = await httpClient.GetAsync(url);

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var brands = JsonSerializer.Deserialize<List<Brand>>(json, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                BrandSuggestions.ItemsSource = brands;
                BrandSuggestions.IsVisible = brands != null && brands.Count > 0;
            }
            else
            {
                BrandSuggestions.IsVisible = false;
            }

        }
        catch (Exception ex)
        {
            Console.WriteLine($"API error: {ex.Message}");
            await DisplayAlert("Error", "Could not fetch client list. " + ex.Message, "OK");
            BrandSuggestions.IsVisible = false;
        }
    }
    private Brand _selectedBrand;
    private void BrandSuggestions_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Brand selectedBrand)
        {
            BrandEntry.Text = selectedBrand.BrandName;
            _selectedBrand = selectedBrand;
            BrandSuggestions.IsVisible = false;
            BrandSuggestions.SelectedItem = null;
        }
    }

    private void VisitTime_PropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(TimePicker.Time))
        {
            var timePicker = (TimePicker)sender;
            var selected = timePicker.Time;

            // Round to nearest 15-minute interval
            var rounded = TimeSpan.FromMinutes(Math.Round(selected.TotalMinutes / 15.0) * 15);
            timePicker.Time = rounded;
        }
    }

    private string _selectedVisitTo = "A";
    private void OnUserTypeChanged(object sender, CheckedChangedEventArgs e)
    {
        if (!(sender is RadioButton rb) || !rb.IsChecked)
            return;

        if (rb.Value?.ToString() == "Agency")
        {
            _selectedVisitTo = "A";
            AgencyEntrySection.IsVisible = true;
            ClientEntrySection.IsVisible = false;
        }
        else if (rb.Value?.ToString() == "Client")
        {
            _selectedVisitTo = "C";
            ClientEntrySection.IsVisible = true;
            AgencyEntrySection.IsVisible = false;
        }
    }

    private string _selectedFollowupVisitTo = "A";
    private void OnUserFollowChanged(object sender, CheckedChangedEventArgs e)
    {
        if (!(sender is RadioButton rb) || !rb.IsChecked)
            return;

        if (rb.Value?.ToString() == "Agency")
        {
            _selectedFollowupVisitTo = "A";
        }
        else if (rb.Value?.ToString() == "Client")
        {
            _selectedFollowupVisitTo = "C";
        }
    }

    private string _selectedFollowupMode = "V";
    private void OnUserModeChanged(object sender, CheckedChangedEventArgs e)
    {
        if (!(sender is RadioButton rb) || !rb.IsChecked)
            return;

        if (rb.Value?.ToString() == "Visit")
        {
            _selectedFollowupMode = "V";
        }
        if (rb.Value?.ToString() == "Call")
        {
            _selectedFollowupMode = "C";
        }
        else if (rb.Value?.ToString() == "NoFollowUp")
        {
            _selectedFollowupMode = "N";
        }
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        try
        {
            LoadingOverlay.IsVisible = true;
            LoadingIndicator.IsRunning = true;

            double? latitude = null;
            double? longitude = null;
            Location? location = null;

            
            var status = await Permissions.CheckStatusAsync<Permissions.LocationWhenInUse>();

            if (status != PermissionStatus.Granted)
            {
                status = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();

                    
            }
            if (status == PermissionStatus.Granted)
            {
                try
                {
                    location = await Geolocation.GetLastKnownLocationAsync();
                    if (location == null)
                    {
                        location = await Geolocation.GetLocationAsync(new GeolocationRequest
                        {
                            DesiredAccuracy = GeolocationAccuracy.Medium,
                            Timeout = TimeSpan.FromSeconds(10)
                        });
                    }

                    if (location != null)
                    {
                        latitude = location.Latitude;
                        longitude = location.Longitude;
                    }
                    else
                    {
                        bool retry = await DisplayAlert("Location Unavailable", "GPS not available. Save without location?", "Yes", "No");
                        if (!retry)
                        {
                            // User said No, skip saving and return
                            return;
                        }
                    }
                }
                catch (Exception)
                {
                    bool retry = await DisplayAlert("Location Error", "Failed to get location. Save without it?", "Yes", "No");
                    if (!retry)
                    {
                        return;
                    }
                }
            }
            else
            {
                bool continueWithout = await DisplayAlert("Location Off", "Location is off. Do you want to save without location?", "Yes", "No");
                if (!continueWithout)
                {
                    return;
                }
            }
            //  Build master data
            var masterData = new
            {
                visitTo = _selectedVisitTo, // or bind from selected radio
                mainCat = MainCat.SelectedIndex >= 0 ? MainCat.SelectedIndex + 1 : (int?)null,
                subCat = SubCat.SelectedIndex >= 0 ? SubCat.SelectedIndex + 1 : (int?)null,
                agencyClientId = _selectedVisitTo == "C"
                                    ? (_selectedClient?.Id ?? 0)
                                    : (_selectedAgency?.Id ?? 0),
                brandId = _selectedBrand?.Id ?? 0,
                visitDate = VisitDatePicker.Date,
                visitTime = VisitTime.Time,
                minutesOfMeetings = MeetingNotes.Text,
                prVisit = IsPRCheckBox.IsChecked,
                newExecutive = IsNewExeCheckBox.IsChecked,
                newexecutiveName = newexename.Text,
                followupVisitTo = _selectedFollowupVisitTo,
                followupVisitMode = _selectedFollowupMode,
                followupVisitTime = VisitTime.Time.ToString(@"hh\:mm\:ss"),
                followupVisitDate = VisitDatePicker.Date,
                recAddedBy = Preferences.Get("user_id", string.Empty),
                recAddedDatetime = DateTime.Now,
                windowsId = DeviceInfo.Platform.ToString(),
                systemName = DeviceInfo.Current.Name,
                generationDateTime = DateTime.Now,
                mode = "M"
            };

            //  Post master record
            var httpClient = new HttpClient();
            //var masterJson = JsonSerializer.Serialize(masterData);

            var options = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };
            options.Converters.Add(new MauiApp_Contact.Converters.DateOnlyConverter());
            options.Converters.Add(new MauiApp_Contact.Converters.TimeSpanConverter());

            var masterJson = JsonSerializer.Serialize(masterData, options);


            var masterResponse = await httpClient.PostAsync(
                "http://172.17.0.16:89/api/AddContact/add",
                new StringContent(masterJson, Encoding.UTF8, "application/json"));

            if (!masterResponse.IsSuccessStatusCode)
            {
                string errorDetails = await masterResponse.Content.ReadAsStringAsync();
                Console.WriteLine($"API Error Response: {errorDetails}");

                await DisplayAlert("Error", "Failed to save master contact.", "OK");
                return;
            }

            var masterResult = JsonDocument.Parse(await masterResponse.Content.ReadAsStringAsync());
            int contactId = masterResult.RootElement.GetProperty("recId").GetInt32();

            var detailData = new
            {
                contactreport = contactId,
                latitude = latitude,
                longitude = longitude
            };

            var detailJson = JsonSerializer.Serialize(detailData);
            var detailResponse = await httpClient.PostAsync(
                "http://172.17.0.16:89/api/AddContactDetail/add-details",
                new StringContent(detailJson, Encoding.UTF8, "application/json"));

            if (!detailResponse.IsSuccessStatusCode)
            {
                await DisplayAlert("Error", "Failed to save location details.", "OK");
                return;
            }

            await DisplayAlert("Success", "Contact saved successfully.", "OK");

            ClearForm();

        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
        finally
        {
            LoadingIndicator.IsRunning = false;
            LoadingOverlay.IsVisible = false;
        }
    }
       
    private void ClearForm()
    {
        // Clear text entries
        ClientEntry.Text = string.Empty;
        AgencyEntry.Text = string.Empty;
        BrandEntry.Text = string.Empty;
        MeetingNotes.Text = string.Empty;
        newexename.Text = string.Empty;

        // Clear suggestions
        ClientSuggestions.ItemsSource = null;
        ClientSuggestions.IsVisible = false;

        AgencySuggestions.ItemsSource = null;
        AgencySuggestions.IsVisible = false;

        BrandSuggestions.ItemsSource = null;
        BrandSuggestions.IsVisible = false;

        // Reset checkboxes
        IsPRCheckBox.IsChecked = false;
        IsNewExeCheckBox.IsChecked = false;

        // Reset date and time
        VisitDatePicker.Date = DateTime.Now;
        VisitTime.Time = TimeSpan.FromHours(9);
        NextVisitTime.Time = TimeSpan.FromHours(9);

        LoadMaincatListAsync();
        MainCat_SelectedIndexChanged(null, null);
        
        // Reset radio selections (if needed, programmatically check default radio buttons)
        _selectedVisitTo = "A";
        _selectedFollowupVisitTo = "A";
        _selectedFollowupMode = "V";

        // Hide/show sections
        AgencyEntrySection.IsVisible = true;
        ClientEntrySection.IsVisible = false;

        // Reset selected models
        _selectedClient = null;
        _selectedAgency = null;
        _selectedBrand = null;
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