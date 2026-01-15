using MauiApp_Billing.Class;
using System.Collections.ObjectModel;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace MauiApp_Billing;

public partial class AdBookiingDetail : ContentPage
{
    public ObservableCollection<AdBookiingDetail> AdBooking { get; set; } = new();
    public ObservableCollection<SelectedItemDetail> SelectedDetails { get; set; } = new();

    private readonly AdBookingData _bookingData;
    private readonly List<AdBookingDetailData>  _bookingdetailData=new();

    private List<(SelectedItemDetail Display, GroupCompany Station, Pubpage Page, PositionOption Position)> _detailMappings
    = new();

    public string BookingSummary { get; set; }

    public AdBookiingDetail(AdBookingData bookingData)
	{
		InitializeComponent();

        _bookingData = bookingData;
        //BookingSummary = $"User: {_bookingData.RecAddedBy}, Publication: {_bookingData.PublicationName}, " +
        //    $"Date: {_bookingData.BookingDate:dd-MM-yyyy}, Client: {_bookingData.ClientName}, Agency: {_bookingData.AgencyName}";

        BindingContext = this;
        

        LoadStationListAsync();
        LoadPubPageListAsync(_bookingData.PublicationId);
        LoadPositionOptions();

    }

    private async void LoadStationListAsync()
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

    private async void LoadPubPageListAsync(int pubId)
    {
        try
        {
            HttpClient client = new HttpClient();
            var response = await client.GetAsync($"http://172.17.0.16:88/pubpage?pubid={pubId}");

            if (response.IsSuccessStatusCode)
            {
                var json = await response.Content.ReadAsStringAsync();
                var groups = JsonSerializer.Deserialize<List<Pubpage>>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });
                if (groups != null)
                {
                    PagePicker.ItemsSource = groups;
                    PagePicker.ItemDisplayBinding = new Binding("Caption");

                    //Select first item
                    if (groups.Count > 0)
                        PagePicker.SelectedIndex = 0;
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

    private void LoadPositionOptions()
    {
        var coloropt = new List<PositionOption>
        {
            new PositionOption { Id = "NRM", Name = "Normal" },
            new PositionOption { Id = "CRT", Name = "Creative" },
            new PositionOption { Id = "HNG", Name = "Hanging" },
            new PositionOption { Id = "BPP", Name = "Back Page Panel" },
            new PositionOption { Id = "BZR", Name = "Bazar" },
            new PositionOption { Id = "EDG", Name = "Education Guide" },
            new PositionOption { Id = "CLD", Name = "Classified Display" },
            new PositionOption { Id = "CLP", Name = "Clasified Panel" },
            new PositionOption { Id = "TND", Name = "Tender" },
            new PositionOption { Id = "WNT", Name = "Wanted" },
            new PositionOption { Id = "FNC", Name = "Financial" }
        };

        PositionPicker.ItemsSource = coloropt;
        PositionPicker.ItemDisplayBinding = new Binding("Name");
        PositionPicker.SelectedIndex = 0; // This selects "Normal" by default
    }

    private void OnSelectClicked(object sender, EventArgs e)
    {
        if (BaseStation.SelectedItem is GroupCompany selectedStation &&
            PagePicker.SelectedItem is Pubpage selectedPage &&
            PositionPicker.SelectedItem is PositionOption selectedPosition)
        {
            var displayItem = new SelectedItemDetail
            {
                Station = selectedStation.GroupCompName,
                Page = selectedPage.Caption,
                Position = selectedPosition.Name
            };
            SelectedDetails.Add(displayItem);

            // 2. Store object mapping for API
            _detailMappings.Add((displayItem, selectedStation, selectedPage, selectedPosition));
        }
        else
        {
            DisplayAlert("Warning", "Please select all dropdowns.", "OK");
        }
    }

    private void OnRemoveClicked(object sender, EventArgs e)
    {
        if (sender is Button btn && btn.CommandParameter is SelectedItemDetail item)
        {
            SelectedDetails.Remove(item);
            _detailMappings.RemoveAll(x => x.Display == item);
        }
    }

    //private async void OnInsertAdClicked(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        using HttpClient client = new HttpClient();

    //        // Step 1: Post to Master Table
    //        var masterJson = JsonSerializer.Serialize(_bookingData);
    //        Console.WriteLine("MASTER JSON:\n" + masterJson);

    //        var masterContent = new StringContent(masterJson, System.Text.Encoding.UTF8, "application/json");
    //        var masterResponse = await client.PostAsync("http://172.17.0.16:88/api/AdBooking/add", masterContent);

    //        if (!masterResponse.IsSuccessStatusCode)
    //        {
    //            Console.WriteLine("Master API failed. Status: " + masterResponse.StatusCode);
    //            var err = await masterResponse.Content.ReadAsStringAsync();
    //            Console.WriteLine("Master API Response:\n" + err);
    //            await DisplayAlert("Error", "Failed to insert master record.", "OK");
    //            return;
    //        }

    //        // Deserialize the response properly
    //        var masterResponseContent = await masterResponse.Content.ReadAsStringAsync();
    //        Console.WriteLine("Master Response:\n" + masterResponseContent);

    //        var bookingResponse = JsonSerializer.Deserialize<BookingResponse>(masterResponseContent, new JsonSerializerOptions
    //        {
    //            PropertyNameCaseInsensitive = true
    //        });

    //        if (bookingResponse == null || !bookingResponse.Success)
    //        {
    //            await DisplayAlert("Error", "Invalid response from master booking API.", "OK");
    //            return;
    //        }

    //        int bookingId = bookingResponse.RecId;

    //        // Step 2: Prepare Detail Records
    //        var detailList = SelectedDetails.Select(item => new
    //        {
    //            BookingId = bookingId,
    //            Station = item.Station,
    //            Page = item.Page,
    //            Position = item.Position
    //        }).ToList();

    //        var detailJson = JsonSerializer.Serialize(detailList);
    //        Console.WriteLine("DETAIL JSON:\n" + detailJson);

    //        var detailContent = new StringContent(detailJson, System.Text.Encoding.UTF8, "application/json");
    //        var detailResponse = await client.PostAsync("http://172.17.0.16:88/api/AdBookingDetail/add-details", detailContent);

    //        if (!detailResponse.IsSuccessStatusCode)
    //        {
    //            Console.WriteLine("Detail API failed. Status: " + detailResponse.StatusCode);
    //            var err = await detailResponse.Content.ReadAsStringAsync();
    //            Console.WriteLine("Detail API Response:\n" + err);
    //            await DisplayAlert("Error", "Failed to insert ad details.", "OK");
    //            return;
    //        }

    //        var detailResp = await detailResponse.Content.ReadAsStringAsync();
    //        Console.WriteLine("Detail Response:\n" + detailResp);

    //        await DisplayAlert("Success", "Ad booking inserted successfully!", "OK");
    //        SelectedDetails.Clear(); // Clear UI after success

    //    }
    //    catch (Exception ex)
    //    {
    //        await DisplayAlert("Exception", ex.Message, "OK");
    //    }
    //}

    //private async void OnInsertAdClicked(object sender, EventArgs e)
    //{
    //    try
    //    {
    //        using HttpClient client = new HttpClient();

    //        // 1. Simulate both payloads
    //        var masterJson = JsonSerializer.Serialize(_bookingData);
    //        var detailList = SelectedDetails.Select(item => new
    //        {
    //            // No BookingId yet — will be added after master insert
    //            Station = item.Station,
    //            Page = item.Page,
    //            Position = item.Position
    //        }).ToList();
    //        var detailJson = JsonSerializer.Serialize(detailList);

    //        Console.WriteLine("MASTER JSON:\n" + masterJson);
    //        Console.WriteLine("DETAIL JSON:\n" + detailJson);

    //        // 2. OPTIONAL: Do a dry-run validation call if your API supports it
    //        // (Skip this if not supported)

    //        // 3. Try inserting master first
    //        var masterContent = new StringContent(masterJson, System.Text.Encoding.UTF8, "application/json");
    //        var masterResponse = await client.PostAsync("http://172.17.0.16:88/api/AdBooking/add", masterContent);

    //        if (!masterResponse.IsSuccessStatusCode)
    //        {
    //            await DisplayAlert("Error", "Failed to insert master record.", "OK");
    //            return;
    //        }

    //        var masterResponseContent = await masterResponse.Content.ReadAsStringAsync();
    //        var bookingResponse = JsonSerializer.Deserialize<BookingResponse>(masterResponseContent, new JsonSerializerOptions
    //        {
    //            PropertyNameCaseInsensitive = true
    //        });

    //        if (bookingResponse == null || !bookingResponse.Success)
    //        {
    //            await DisplayAlert("Error", "Invalid master booking response.", "OK");
    //            return;
    //        }

    //        int bookingId = bookingResponse.RecId;

    //        // 4. Attach BookingId and send detail now
    //        var fullDetailList = SelectedDetails.Select(item => new
    //        {
    //            BookingId = bookingId,
    //            Station = item.Station,
    //            Page = item.Page,
    //            Position = item.Position
    //        }).ToList();
    //        var fullDetailJson = JsonSerializer.Serialize(fullDetailList);
    //        Console.WriteLine("FINAL DETAIL JSON:\n" + fullDetailJson);

    //        var detailContent = new StringContent(fullDetailJson, System.Text.Encoding.UTF8, "application/json");
    //        var detailResponse = await client.PostAsync("http://172.17.0.16:88/api/AdBookingDetail/add-details", detailContent);

    //        if (!detailResponse.IsSuccessStatusCode)
    //        {
    //            var errorContent = await detailResponse.Content.ReadAsStringAsync();
    //            Console.WriteLine("Detail API failed.");
    //            Console.WriteLine("Status Code: " + detailResponse.StatusCode);
    //            Console.WriteLine("Response Content: " + errorContent);
    //            Console.WriteLine("Sent Detail JSON:\n" + fullDetailJson);

    //            await DisplayAlert("Error", "Detail insertion failed. Master will not be committed.\n\n" +
    //                $"Status: {detailResponse.StatusCode}\n{errorContent}", "OK");
    //            return;
    //        }


    //        await DisplayAlert("Success", "Ad booking and details inserted successfully!", "OK");
    //        SelectedDetails.Clear();
    //    }
    //    catch (Exception ex)
    //    {
    //        Console.WriteLine("Exception:\n" + ex.ToString());
    //        await DisplayAlert("Exception", ex.Message, "OK");
    //    }
    //}

    private async void OnInsertAdClicked(object sender, EventArgs e)
    {
        try
        {
            // Enforce string length limits based on database schema
            _bookingData.Ro = Truncate(_bookingData.Ro, 25);
            _bookingData.Caption = Truncate(_bookingData.Caption, 100);
            _bookingData.Color = Truncate(_bookingData.Color, 2);
            _bookingData.Material = Truncate(_bookingData.Material, 2);
            _bookingData.Remarks = Truncate(_bookingData.Remarks, 255);
            _bookingData.RecAddedBy = Truncate(_bookingData.RecAddedBy, 15);
            _bookingData.RecEditedBy = Truncate(_bookingData.RecEditedBy, 15);
            _bookingData.WindowsId = Truncate(_bookingData.WindowsId, 25);
            _bookingData.SystemName = Truncate(_bookingData.SystemName, 31);

            using HttpClient client = new HttpClient();

            // Step 1: Master Insert
            //var masterJson = JsonSerializer.Serialize(_bookingData);
            var masterJson = JsonSerializer.Serialize(_bookingData, new JsonSerializerOptions
            {
                PropertyNamingPolicy = null,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
            });


            Console.WriteLine("MASTER JSON:\n" + masterJson);

            var masterContent = new StringContent(masterJson, Encoding.UTF8, "application/json");
            var masterResponse = await client.PostAsync("http://172.17.0.16:88/api/AdBooking/add", masterContent);

            var masterResponseContent = await masterResponse.Content.ReadAsStringAsync();
            Console.WriteLine("MASTER RESPONSE:\n" + masterResponseContent);

            if (!masterResponse.IsSuccessStatusCode)
            {
                await DisplayAlert("Error", $"Failed to insert master record.\n{masterResponseContent}", "OK");
                return;
            }

            //var masterResponseContent = await masterResponse.Content.ReadAsStringAsync();
            //Console.WriteLine("MASTER RESPONSE:\n" + masterResponseContent);

            var bookingResponse = JsonSerializer.Deserialize<BookingResponse>(masterResponseContent, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (bookingResponse == null || !bookingResponse.Success)
            {
                await DisplayAlert("Error", "Invalid master booking response.", "OK");
                return;
            }

            int bookingId = bookingResponse.RecId;

            // Step 2: Prepare detail list from mapping
            var fullDetailList = _detailMappings.Select(x => new AdBookingDetailData
            {
                BookingRegisterId = bookingId,
                GroupCompId = x.Station.GroupCompId,
                PubPageId = x.Page.Id,
                PagePosition = x.Position.Id
            }).ToList();

            //var detailJson = JsonSerializer.Serialize(fullDetailList);
            var detailJson = JsonSerializer.Serialize(fullDetailList, new JsonSerializerOptions
            {
                PropertyNamingPolicy = null,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
            });

            Console.WriteLine("DETAIL JSON:\n" + detailJson);

            var detailContent = new StringContent(detailJson,Encoding.UTF8, "application/json");
            var detailResponse = await client.PostAsync("http://172.17.0.16:88/api/AdBookingDetail/add-details", detailContent);

            if (!detailResponse.IsSuccessStatusCode)
            {
                var errorContent = await detailResponse.Content.ReadAsStringAsync();
                Console.WriteLine("Detail API failed. Status: " + detailResponse.StatusCode);
                Console.WriteLine("Error Response:\n" + errorContent);

                await DisplayAlert("Error", "Detail insertion failed. Master will not be committed.\n" +
                    $"Status: {detailResponse.StatusCode}\n{errorContent}", "OK");
                return;
            }

            await DisplayAlert("Success", "Ad booking and details inserted successfully!", "OK");
            SelectedDetails.Clear();
            _detailMappings.Clear();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Exception:\n" + ex.ToString());
            await DisplayAlert("Exception", ex.Message, "OK");
        }
    }

    private async void OnVerificationClicked(object sender, EventArgs e)
    {
        Application.Current.MainPage = new NavigationPage(new AdVerificationPage());

        //await Navigation.PushAsync(new AdVerificationPage());
    }

    private string Truncate(string? input, int maxLength)
    {
        if (string.IsNullOrEmpty(input)) return input ?? string.Empty;
        return input.Length > maxLength ? input.Substring(0, maxLength) : input;
    }

}