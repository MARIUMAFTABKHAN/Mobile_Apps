using MauiApp_Contact.Class;
using System.Collections.ObjectModel;
using System.Text.Json;
using Microsoft.Maui.Controls;
using System.Collections.Generic;
using System.Windows.Input;
namespace MauiApp_Contact;

public partial class DashboardAdmin : ContentPage
{
    public ObservableCollection<DetailUserData> WeekData { get; set; } = new();
    public ICommand ShowMapCommand { get; }

    public DashboardAdmin(string userid)
	{
		InitializeComponent();

        NavigationPage.SetHasBackButton(this, false);

        BindingContext = this;

        ShowMapCommand = new Command<DetailUserData>(OnShowMapClicked);
        DrawerView.CloseRequested += OnDrawerCloseRequested;

        LoadDashboardAdmindataAsync(userid);

    }

    private async void OnShowMapClicked(DetailUserData data)
    {
        //if (data == null || data.Latitude == 0 || data.Longitude == 0)
        //{
        //    await DisplayAlert("Error", "Location not available.", "OK");
        //    return;
        //}

        //await Navigation.PushModalAsync(new MapPopupPage(data.Latitude.Value, data.Longitude.Value));
        if (data == null || data.Latitude == null || data.Longitude == null ||
            data.Latitude == 0 || data.Longitude == 0)
        {
            await DisplayAlert("LOCATION", "Location is not entered.", "OK");
            return;
        }

        // await Navigation.PushModalAsync(new MapPage(data.Latitude.Value, data.Longitude.Value));
        ShowMapPopup(data.Latitude.Value, data.Longitude.Value);
    }

    private void ShowMapPopup(double latitude, double longitude)
    {
        string html = $@"
                        <html>
                        <body style='margin:0;padding:0;'>
                            <iframe width='100%' height='100%' frameborder='0' style='border:0'
                                src='https://www.google.com/maps?q={latitude},{longitude}&output=embed' allowfullscreen>
                            </iframe>
                        </body>
                        </html>";

        MapPopupWebView.Source = new HtmlWebViewSource { Html = html };
        MapPopupOverlay.IsVisible = true;
    }
    private void CloseMapPopup_Clicked(object sender, EventArgs e)
    {
        MapPopupOverlay.IsVisible = false;
        MapPopupWebView.Source = null;
    }



    private async void LoadDashboardAdmindataAsync(string userid)
    {
        try
        {
            using HttpClient client = new();
            var response = await client.GetAsync($"http://172.17.0.16:89/api/DashboardAll/GetWeeklyReports/{userid}");

            if (!response.IsSuccessStatusCode)
            {
                await DisplayAlert("Error", "Could not fetch data.", "OK");
                return;
            }

            var json = await response.Content.ReadAsStringAsync();
            var datas = JsonSerializer.Deserialize<List<DetailUserData>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            WeekData.Clear();
            foreach (var data in datas)
            {
                WeekData.Add(new DetailUserData
                {
                    AgecnyClientname = data.AgecnyClientname,
                    brandName = data.brandName,
                    visitdate = data.visitdate,
                    visittime = data.visittime,
                    Latitude=data.Latitude,
                    Longitude = data.Longitude,
                    mode=data.mode
                });
            }

        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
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