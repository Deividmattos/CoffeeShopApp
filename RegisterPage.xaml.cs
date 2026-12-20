
using CoffeeShopApp.Services;

namespace CoffeeShopApp;

public partial class RegisterPage : ContentPage
{
    private readonly AuthService _authService;

    public RegisterPage(AuthService authService)
    {
        InitializeComponent();
        _authService = authService;
    }

    private async void OnRegisterClicked(object sender, EventArgs e)
    {
        MessageLabel.Text = string.Empty;

        var result = await _authService.RegisterAsync(
            FullNameEntry.Text ?? string.Empty,
            EmailEntry.Text ?? string.Empty,
            PasswordEntry.Text ?? string.Empty,
            ConfirmPasswordEntry.Text ?? string.Empty
        );

        MessageLabel.Text = result.Message;

        if (result.Success)
        {
            MessageLabel.TextColor = Colors.Green;

            FullNameEntry.Text = string.Empty;
            EmailEntry.Text = string.Empty;
            PasswordEntry.Text = string.Empty;
            ConfirmPasswordEntry.Text = string.Empty;
        }
        else
        {
            MessageLabel.TextColor = Colors.Red;
        }
    }

    private async void OnBackToLoginClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}
