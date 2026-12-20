
using Microsoft.Extensions.DependencyInjection;
using CoffeeShopApp.Data;

namespace CoffeeShopApp;

public partial class App : Application
{
    private readonly AppDatabase _database;

    public App(AppDatabase database)
    {
        InitializeComponent();
        _database = database;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new AppShell());
    }

    protected override async void OnStart()
    {
        base.OnStart();

        await _database.InitializeAsync();
    }
}
