using Senokos;

namespace Senokos.Pages;

public partial class NewCalculationPage : ContentPage
{
    public NewCalculationPage()
    {
        InitializeComponent();

        CalculationNameEntry.Text =
            DateTime.Now.ToString("dd.MM.yyyy HH:mm");
    }

    private void BackButton_Clicked(object sender, EventArgs e)
    {
        Application.Current!.Windows[0].Page =
            new MainPage();
    }

    private void ContinueButton_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(CalculationNameEntry.Text))
        {
            DisplayAlert(
                "Ошибка",
                "Введите название расчёта.",
                "OK");

            return;
        }

        Application.Current!.Windows[0].Page =
            new CalculationTypePage();
    }
}