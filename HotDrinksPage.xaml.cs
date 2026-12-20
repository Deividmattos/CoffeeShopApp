
namespace CoffeeShopApp;

public partial class HotDrinksPage : ContentPage
{
    public HotDrinksPage()
    {
        InitializeComponent();
    }

    private void OnEspressoQuantityChanged(object sender, ValueChangedEventArgs e)
    {
        EspressoQuantityLabel.Text = $"Quantity: {e.NewValue:F0}";
    }
}
