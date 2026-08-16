namespace Senokos.Pages;

public partial class SplashPage : ContentPage
{
    public SplashPage()
    {
        InitializeComponent();

        Loaded += SplashPage_Loaded;
    }

    private async void SplashPage_Loaded(object? sender, EventArgs e)
    {
        await Task.Delay(1500);

        await Navigation.PushAsync(new MainPage());
    }
}