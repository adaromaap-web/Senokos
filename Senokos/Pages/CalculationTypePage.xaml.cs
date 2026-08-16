using Senokos;

namespace Senokos.Pages;

public partial class CalculationTypePage : ContentPage
{
    public CalculationTypePage()
    {
        InitializeComponent();
    }

    private void BackButton_Clicked(object sender, EventArgs e)
    {
        Application.Current!.Windows[0].Page =
            new NewCalculationPage();
    }

    private void BillsButton_Clicked(object sender, EventArgs e)
    {
        Application.Current!.Windows[0].Page =
            new CashTypePage();
    }

    private async void CoinsButton_Clicked(object sender, EventArgs e)
    {
        await DisplayAlert(
            "В разработке",
            "Раздел монет пока не реализован.",
            "OK");
    }
}