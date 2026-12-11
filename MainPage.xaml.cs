
namespace CoffeeShopApp;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

private void OnImageSizeChanged(object sender, ValueChangedEventArgs e)
{
    CoffeeImage.Scale = e.NewValue / 150.0;
    ImageSizeLabel.Text = $"Image size: {e.NewValue:F0}";
}

    private void OnTextSliderChanged(object sender, ValueChangedEventArgs e)
    {
        PreviewLabel.FontSize = e.NewValue;
    }

    private void OnResetTextClicked(object sender, EventArgs e)
    {
        TextSlider.Value = 18;
        PreviewLabel.FontSize = 18;
    }

    private void OnCoffeeSelected(object sender, CheckedChangedEventArgs e)
    {
        if (sender is RadioButton radioButton && e.Value)
        {
            CoffeeSelectionLabel.Text =
                $"Selected coffee: {radioButton.Content}";
        }
    }

    private void OnResetCoffeeClicked(object sender, EventArgs e)
    {
        foreach (var child in ((VerticalStackLayout)CoffeeSelectionLabel.Parent).Children)
        {
            if (child is RadioButton radioButton &&
                radioButton.Content?.ToString() == "Espresso")
            {
                radioButton.IsChecked = true;
                break;
            }
        }
    }

    private void OnNameTextChanged(object sender, TextChangedEventArgs e)
    {
        GreetingLabel.Text = string.IsNullOrWhiteSpace(e.NewTextValue)
            ? "Your name will appear here."
            : $"Welcome, {e.NewTextValue}!";
    }

    private void OnResetNameClicked(object sender, EventArgs e)
    {
        NameEntry.Text = string.Empty;
        GreetingLabel.Text = "Your name will appear here.";
    }
}
