namespace MauiApp_Billing;

using MauiApp_Billing.Class;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Text.Json;

public partial class AdVerificationPage : ContentPage
{
    public ObservableCollection<AdVerification> TodayBookings { get; set; } = new();
    public DateTime SelectedDate { get; set; } = DateTime.Today;

    public AdVerificationPage()
	{
        InitializeComponent();
        BindingContext = this;

        LoadTodayBookingsAsync(SelectedDate);
    }

    private async void LoadTodayBookingsAsync(DateTime date)
    {
        try
        {
            using HttpClient client = new();
            var formattedDate = date.ToString("yyyy-MM-dd");
           // var today ="2025-05-07";
            var response = await client.GetAsync($"http://172.17.0.16:88/api/Verification/getbydate?date={formattedDate}");

            if (!response.IsSuccessStatusCode)
            {
                await DisplayAlert("Error", "Could not fetch today's bookings.", "OK");
                return;
            }

            var json = await response.Content.ReadAsStringAsync();
            var bookings = JsonSerializer.Deserialize<List<AdVerification>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
           // Console.WriteLine($"Fetched {bookings?.Count} bookings.");

            TodayBookings.Clear();
            foreach (var booking in bookings)
            {
                TodayBookings.Add(new AdVerification
                {
                    Client = booking.Client,
                    Agency = booking.Agency,
                    Publication = booking.Publication,
                    BookingDate = booking.BookingDate,
                    IsConfirmed = booking.IsConfirmed
                });
            }
                
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    public class ConfirmToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return (value is bool b && b) ? Colors.Green : Colors.Red;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }

    private void OnDateSelected(object sender, DateChangedEventArgs e)
    {
        if (e.NewDate != null)
            LoadTodayBookingsAsync(e.NewDate);
    }

    protected override bool OnBackButtonPressed()
    {
        MainThread.BeginInvokeOnMainThread(async () =>
        {
            await Navigation.PushAsync(new AdBooking());
            Navigation.RemovePage(this); // Optional: remove current page
        });

        return true;
    }

    private async void OnAdBookingClicked(object sender, EventArgs e)
    {
        Application.Current.MainPage = new NavigationPage(new AdBooking());
    }
}