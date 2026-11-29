namespace NET11.MauiBlazorHybridApp;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();
    }

    protected override Window CreateWindow(IActivationState? activationState) =>
        new(new MainPage()) { Title = "NET11.MauiBlazorHybridApp" };
}
