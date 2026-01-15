using System.Text.Json;
using System.Text;

namespace MauiApp_Billing;

public partial class LoginPage : ContentPage
{
    private readonly HttpClient _httpClient;

    public LoginPage()
	{
		InitializeComponent();
        _httpClient = new HttpClient();
    }

    private async void Button_Clicked(object sender, EventArgs e)
    {
        var userId = UsernameEntry.Text?.Trim();
        var password = PasswordEntry.Text?.Trim();

        if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(password))
        {
            MessageLabel.Text = "Please enter username and password.";
            MessageLabel.IsVisible = true;
            return;
        }
        LoadingIndicator.IsRunning = true;
        LoadingIndicator.IsVisible = true;
        MessageLabel.IsVisible = false;

        try
        {
            var loginData = new
            {
                UserId = userId,
                Password = password
            };

            var json = JsonSerializer.Serialize(loginData);
            var content = new StringContent(json, Encoding.UTF8, "application/json");
            
            var response = await _httpClient.PostAsync("http://172.17.0.16:88/login", content);

            LoadingIndicator.IsRunning = false;
            LoadingIndicator.IsVisible = false;

            if (response.IsSuccessStatusCode)
            {
                var responseContent = await response.Content.ReadAsStringAsync();
                var loginResponse = JsonSerializer.Deserialize<LoginResponse>(responseContent, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (loginResponse != null && loginResponse.Success)
                {
                    // ✅ Save JWT token securely
                    Preferences.Set("access_token", loginResponse.Token);

                    // Optionally save user info too
                    Preferences.Set("user_id", loginResponse.User.UserId);

                    // Optionally save user info too
                    Preferences.Set("user_name", loginResponse.User.UserName);

                    // Display success
                    await DisplayAlert("Welcome", $"Hello {loginResponse.User.UserName}!", "OK");

                    //await DisplayAlert("Welcome", $"Hello {loginResponse.User.UserName}!", "OK");

                    // Navigate to HomePage or dashboard page
                    Application.Current.MainPage = new NavigationPage(new DashboardPage());
                }
                else
                {
                    MessageLabel.Text = loginResponse?.Message ?? "Login failed.";
                    MessageLabel.IsVisible = true;
                }
            }
            else
            {
                MessageLabel.Text = "Login request failed. Please try again.";
                MessageLabel.IsVisible = true;
            }
        }
        catch (Exception ex)
        {
            LoadingIndicator.IsRunning = false;
            LoadingIndicator.IsVisible = false;
            MessageLabel.Text = $"Error: {ex.Message}";
            MessageLabel.IsVisible = true;
        }
    }
}
public class LoginResponse
{
    public bool Success { get; set; }
    public string Message { get; set; }
    public string Token { get; set; }
    public UserInfo User { get; set; }
}

public class UserInfo
{
    public string UserName { get; set; }
    public string UserDesignation { get; set; }
    public bool IsAdmin { get; set; }
    public string UserId { get; set; }
}