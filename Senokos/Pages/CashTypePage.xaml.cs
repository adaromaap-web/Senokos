using Senokos;

namespace Senokos.Pages;

public partial class CashTypePage : ContentPage
{
    public CashTypePage()
    {
        InitializeComponent();
    }

    private void BackButton_Clicked(object sender, EventArgs e)
    {
        Application.Current!.Windows[0].Page =
            new CalculationTypePage();
    }
}