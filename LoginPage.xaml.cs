namespace CoffeeShopApp;

public partial class LoginPage : ContentPage
{
    public LoginPage()
    {
        InitializeComponent();
    }

private async void OnLoginClicked(object sender, EventArgs e)
{
    await Shell.Current.GoToAsync(nameof(MenuPage));
}

private async void OnForgotPasswordClicked(object sender, EventArgs e)
{
    string email = EmailEntry.Text;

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
        $"Password reset instructions would be sent to {email}.",
        "OK");
}
}