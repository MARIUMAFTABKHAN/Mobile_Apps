using MauiApp_Billing.Resources.Themes; // Add this to the top

namespace MauiApp_Billing
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            // Read saved preference or use system theme
            string theme = Preferences.Get("AppTheme", "Light");
            ApplyTheme(theme);

            //MainPage = new AppShell();
            MainPage = new NavigationPage(new LoginPage());
        }
        public static void ApplyTheme(string theme)
        {
            Application.Current.Resources.MergedDictionaries.Clear();
            Application.Current.Resources.MergedDictionaries.Add(new DarkTheme());
            //if (theme == "Dark")
            //    Application.Current.Resources.MergedDictionaries.Add(new DarkTheme());
            //else
            //    Application.Current.Resources.MergedDictionaries.Add(new LightTheme());

            Preferences.Set("AppTheme", theme); // Save for future
        }
    }
}
