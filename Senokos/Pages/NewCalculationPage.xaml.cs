namespace Senokos.Pages;

public partial class NewCalculationPage : ContentPage
{
    public NewCalculationPage()
    {
        InitializeComponent();

        CalculationNameEntry.Text = DateTime.Now.ToString("dd.MM.yyyy HH:mm");
    }

    private async void ContinueButton_Clicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(CalculationNameEntry.Text))
        {
            await DisplayAlert(
                "Ошибка",
                "Введите название расчёта.",
                "OK");

            return;
        }

        await DisplayAlert(
            "Расчёт",
            $"Название: {CalculationNameEntry.Text}",
            "OK");
    }
}