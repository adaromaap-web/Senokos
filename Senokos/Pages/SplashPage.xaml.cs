namespace Senokos.Pages;

public partial class SplashPage : ContentPage
{
    public SplashPage()
    {
        InitializeComponent();

        _ = NavigateToMainPage();
    }

    private async Task NavigateToMainPage()
    {
        await Task.Delay(2000);

        Navigation.InsertPageBefore(new MainPage(), this);
        Navigation.RemovePage(this);
    }
}