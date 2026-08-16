using Senokos.Pages;

namespace Senokos;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private async void NewCalculation_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new NewCalculationPage());
    }
}