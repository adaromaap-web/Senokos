using Senokos.Models;

namespace Senokos.Pages;

public partial class CashTypePage : ContentPage
{
    private readonly CashCalculation _calculation;

    public CashTypePage()
        : this(new CashCalculation())
    {
    }

    public CashTypePage(CashCalculation calculation)
    {
        InitializeComponent();

        _calculation = calculation;

        UpdateTotal();
    }

    private void UpdateTotal()
    {
        TotalLabel.Text = $"Общая сумма: {_calculation.Total:N0} ₽";
    }

    private void BackButton_Clicked(object sender, EventArgs e)
    {
        Application.Current!.Windows[0].Page =
            new CalculationTypePage(_calculation);
    }
    private void Bill5_Tapped(object sender, TappedEventArgs e)
    {
        OpenBill(5, "rub_5.jpg");
    }

    private void Bill10_Tapped(object sender, TappedEventArgs e)
    {
        OpenBill(10, "rub_10.jpg");
    }

    private void Bill50_Tapped(object sender, TappedEventArgs e)
    {
        OpenBill(50, "rub_50.jpg");
    }

    private void Bill100_Tapped(object sender, TappedEventArgs e)
    {
        OpenBill(100, "rub_100.jpg");
    }

    private void Bill200_Tapped(object sender, TappedEventArgs e)
    {
        OpenBill(200, "rub_200.jpg");
    }

    private void Bill500_Tapped(object sender, TappedEventArgs e)
    {
        OpenBill(500, "rub_500.jpg");
    }

    private void Bill1000_Tapped(object sender, TappedEventArgs e)
    {
        OpenBill(1000, "rub_1000.jpg");
    }

    private void Bill2000_Tapped(object sender, TappedEventArgs e)
    {
        OpenBill(2000, "rub_2000.jpg");
    }

    private void Bill5000_Tapped(object sender, TappedEventArgs e)
    {
        OpenBill(5000, "rub_5000.jpg");
    }

    private void OpenBill(int denomination, string imageSource)
    {
        Application.Current!.Windows[0].Page =
            new CashCountPage(
                denomination,
                imageSource,
                _calculation);
    }
}