using MauiApp_Contact.Class;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Windows.Input;

namespace MauiApp_Contact;

public partial class ExelistPage : ContentPage,INotifyPropertyChanged
{
    public ObservableCollection<ExeListData> ListData { get; set; } = new();
    private ObservableCollection<ExeListData> _filteredListData = new();
    public ObservableCollection<ExeListData> FilteredListData
    {
        get => _filteredListData;
        set
        {
            _filteredListData = value;
            OnPropertyChanged();
        }
    }

    //private bool isDrawerOpen = false;

    public ExelistPage()
	{
		InitializeComponent();
        NavigationPage.SetHasBackButton(this, false);
        DrawerView.CloseRequested += OnDrawerCloseRequested;
        BindingContext = this;
        LoadExeListAsync();

    }
    private async void LoadExeListAsync()
    {
        try
        {
            using HttpClient client = new();
            
            var response = await client.GetAsync($"http://172.17.0.16:89/api/DashboardAll/GetUser");

            if (!response.IsSuccessStatusCode)
            {
                await DisplayAlert("Error", "Could not fetch Executive List.", "OK");
                return;
            }

            var json = await response.Content.ReadAsStringAsync();
            var data = JsonSerializer.Deserialize<List<ExeListData>>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
            if (data != null)
            {
                ListData = new ObservableCollection<ExeListData>(data);
                FilteredListData = new ObservableCollection<ExeListData>(ListData);
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }
    private async void OnSearchClicked(object sender, EventArgs e)
    {
        try
        {
            //SearchLoader.IsVisible = true;
            //SearchLoader.IsRunning = true;

            await Task.Delay(200); // optional: simulate loading or allow UI to show loader

            string searchText = SearchEntry.Text?.Trim().ToLower() ?? "";
            if (string.IsNullOrWhiteSpace(searchText))
            {
                FilteredListData = new ObservableCollection<ExeListData>(ListData);
            }
            else
            {
                var filtered = ListData
                    .Where(x => !string.IsNullOrEmpty(x.UserName) &&
                                x.UserName.ToLower().Contains(searchText));

                FilteredListData = new ObservableCollection<ExeListData>(filtered);
            }
        }
        finally
        {
            //SearchLoader.IsRunning = false;
            //SearchLoader.IsVisible = false;
        }
    }


    private void OnClearSearch(object sender, EventArgs e)
    {
        SearchEntry.Text = string.Empty;
        FilteredListData = new ObservableCollection<ExeListData>(ListData);
    }

    
    public new event PropertyChangedEventHandler PropertyChanged;
    protected new void OnPropertyChanged([CallerMemberName] string name = null) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    public ICommand UserTappedCommand => new Command<string>(OnUserTapped);

    private async void OnUserTapped(string userId)
    {
        // Navigate to a new page, passing userId
        // await Shell.Current.GoToAsync($"DashboardAdmin?userId={userId}");

        await Application.Current.MainPage.Navigation.PushAsync(new DashboardAdmin(userId));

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