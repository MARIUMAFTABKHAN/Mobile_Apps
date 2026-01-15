namespace MauiApp_Contact;
using Microsoft.Maui.Controls.Maps;
using Microsoft.Maui.Maps;

public partial class MapPopupPage : ContentPage
{
	public MapPopupPage(double latitude, double longitude)
	{
		InitializeComponent();
        var location = new Location(latitude, longitude);
        var pin = new Pin
        {
            Label = "Visit Location",
            Location = location
        };

        MyMap.Pins.Add(pin);
        MyMap.MoveToRegion(MapSpan.FromCenterAndRadius(location, Distance.FromKilometers(1)));
    }
}