using Senokos.Pages;

namespace Senokos;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
    }

    private void NewCalculation_Clicked(object sender, EventArgs e)
    {
        Application.Current!.Windows[0].Page =
            new NewCalculationPage();
    }
}