
using Microsoft.Extensions.DependencyInjection;
using CoffeeShopApp.Services;

namespace CoffeeShopApp;

public partial class LoginPage : ContentPage
{
    private readonly AuthService _authService;

    public LoginPage()
    {
        InitializeComponent();

        _authService = Application.Current!
            .Handler!
            .MauiContext!
            .Services
            .GetRequiredService<AuthService>();
    }


private async void OnLoginClicked(object sender, EventArgs e)
{
    string email = EmailEntry.Text ?? string.Empty;
    string password = PasswordEntry.Text ?? string.Empty;

    // Clear the login fields immediately
    EmailEntry.Text = string.Empty;
    PasswordEntry.Text = string.Empty;

    try
    {
        var result = await _authService.LoginAsync(email, password);

        if (!result.Success)
        {
            await DisplayAlert(
                "Login Failed",
                result.Message,
                "OK");

            return;
        }

        await Shell.Current.GoToAsync(nameof(MenuPage));
    }
    finally
    {
        // Clear temporary credential values
        email = string.Empty;
        password = string.Empty;
    }
}


    private async void OnForgotPasswordClicked(object sender, EventArgs e)
    {
        string email = EmailEntry.Text ?? string.Empty;

        if (string.IsNullOrWhiteSpace(email))
        {
            await DisplayAlert(
                "Forgot Password",
                "Please enter your email address first.",
                "OK");

            return;
        }

        await DisplayAlert(
            "Password Reset",
            "Please contact support to reset your password.",
            "OK");
    }

    private async void OnRegisterClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(RegisterPage));
    }
}
