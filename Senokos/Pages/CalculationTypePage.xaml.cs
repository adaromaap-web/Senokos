using Senokos;
using Senokos.Models;

namespace Senokos.Pages;

public partial class CalculationTypePage : ContentPage
{
    private readonly CashCalculation _calculation;

    public CalculationTypePage(CashCalculation calculation)
    {
        InitializeComponent();

        _calculation = calculation;
    }

    private void BackButton_Clicked(object sender, EventArgs e)
    {
        Application.Current!.Windows[0].Page =
            new NewCalculationPage();
    }

    private void BillsButton_Clicked(object sender, EventArgs e)
    {
        Application.Current!.Windows[0].Page =
            new CashTypePage(_calculation);
    }

    private async void CoinsButton_Clicked(object sender, EventArgs e)
    {
        await DisplayAlert(
            "В разработке",
            "Раздел монет пока не реализован.",
            "OK");
    }
}