namespace MauiApp_Contact;

public partial class HomeDrawerView : ContentView
{
    public event EventHandler CloseRequested;

    public HomeDrawerView()
	{
		InitializeComponent();
	}
    private void OnToggleClicked(object sender, EventArgs e)
    {
        // Raise event to parent to handle drawer closing
        CloseRequested?.Invoke(this, EventArgs.Empty);
    }
    private async void OnContactReportTapped(object sender, EventArgs e)
    {
        await ShowLoaderWhileNavigating(async () =>
        {
            await Navigation.PushAsync(new ContactPage());
        });
    }
    private async void OnRevenueReportTapped(object sender, EventArgs e)
    {
        await ShowLoaderWhileNavigating(async () =>
        {
            await Navigation.PushAsync(new RevenueDashobardPage());
        });
    }
    private async void OnExeListTapped(object sender, EventArgs e)
    {
        await ShowLoaderWhileNavigating(async () =>
        {
            await Navigation.PushAsync(new ExelistPage());
        });
    }

    // Common method
    private async Task ShowLoaderWhileNavigating(Func<Task> navigationTask)
    {
        try
        {
            LoaderOverlay.IsVisible = true;
            await Task.Delay(100); // optional slight delay to show UI
            await navigationTask();
        }
        finally
        {
            LoaderOverlay.IsVisible = false;
        }
    }

    private async void OnLogoutClicked(object sender, EventArgs e)
    {
        bool confirm = await Application.Current.MainPage.DisplayAlert("Logout", "Are you sure you want to exit the app?", "Yes", "No");
        if (confirm)
        {
#if ANDROID
        Android.OS.Process.KillProcess(Android.OS.Process.MyPid());
#elif IOS
        System.Diagnostics.Process.GetCurrentProcess().CloseMainWindow();
#elif WINDOWS
        Application.Current.Quit();
#endif
        }
    }

}