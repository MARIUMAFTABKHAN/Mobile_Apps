using Microsoft.Maui.Controls.PlatformConfiguration;
using Microsoft.Maui.Platform;
using System.IO;
namespace MauiApp_Contact;

public partial class MapPage : ContentPage
{
   

    public MapPage(double latitude, double longitude)
	{
        InitializeComponent();
        ShowGoogleMap(latitude, longitude);

    }

    private void ShowGoogleMap(double lat, double lng)
    {
        string html = $@"
        <html>
        <body style='margin:0;padding:0;'>
            <iframe width='100%' height='100%' frameborder='0' style='border:0'
                src='https://www.google.com/maps?q={lat},{lng}&output=embed' allowfullscreen>
            </iframe>
        </body>
        </html>";

        MapWebView.Source = new HtmlWebViewSource { Html = html };
    }

    //private async void ShowCustomMap(double lat, double lng)
    //{
    //    var base64Logo = await GetLogoBase64Async();

    //    string html = $@"
    //<html>
    //<head>
    //    <meta name='viewport' content='width=device-width, initial-scale=1.0'>
    //    <style>
    //        html, body, #map {{
    //            height: 100%;
    //            margin: 0;
    //            padding: 0;
    //        }}
    //    </style>
    //    <script src='https://maps.googleapis.com/maps/api/js?key=AIzaSyD12KWCfJdVVjJx37hedrwFKlNPS2DoxxQ'></script>
    //    <script>
    //        function loadMap() {{
    //            var location = {{ lat: {lat}, lng: {lng} }};
    //            var map = new google.maps.Map(document.getElementById('map'), {{
    //                zoom: 16,
    //                center: location
    //            }});
    //            new google.maps.Marker({{
    //                position: location,
    //                map: map,
    //                icon: {{
    //                    url: '{base64Logo}',
    //                    scaledSize: new google.maps.Size(40, 40)
    //                }}
    //            }});
    //        }}
    //    </script>
    //</head>
    //<body onload='loadMap()'>
    //    <div id='map'></div>
    //</body>
    //</html>";

    //    MapWebView.Source = new HtmlWebViewSource { Html = html };
    //}

    private async Task<string> GetLogoBase64Async()
    {
    //    var assembly = typeof(MapPage).Assembly;
    //    using var stream = assembly.GetManifestResourceStream("MauiApp_Contact.Resources.Images.logo.png");

        using var stream = await FileSystem.OpenAppPackageFileAsync("logo.png");
        using var ms = new MemoryStream();
        await stream.CopyToAsync(ms);
        string base64 = Convert.ToBase64String(ms.ToArray());
        return $"data:image/png;base64,{base64}";
    }


}