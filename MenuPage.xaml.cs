
namespace CoffeeShopApp;

public partial class MenuPage : ContentPage
{
    public MenuPage()
    {
        InitializeComponent();
    }

    private async void OnHotDrinksClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(HotDrinksPage));
    }
}
