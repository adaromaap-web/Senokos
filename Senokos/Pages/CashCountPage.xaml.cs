using Senokos.Models;

namespace Senokos.Pages;

public partial class CashCountPage : ContentPage
{
    private readonly int _denomination;
    private readonly CashCalculation _calculation;

    private int _count;

    public CashCountPage(
        int denomination,
        string imageSource,
        CashCalculation calculation)
    {
        InitializeComponent();

        _denomination = denomination;
        _calculation = calculation;

        _count = _calculation.GetCount(_denomination);

        BillImage.Source = imageSource;
        DenominationLabel.Text = $"{denomination:N0} ₽";

        UpdateDisplay();
    }

    private void PlusButton_Clicked(object sender, EventArgs e)
    {
        if (_count < 999999999)
        {
            _count++;
            SaveCount();
            UpdateDisplay();
        }
    }

    private void MinusButton_Clicked(object sender, EventArgs e)
    {
        if (_count > 0)
        {
            _count--;
            SaveCount();
            UpdateDisplay();
        }
    }

    private void CountEntry_TextChanged(
        object sender,
        TextChangedEventArgs e)
    {
        string text = e.NewTextValue ?? string.Empty;

        string digitsOnly = new string(
            text.Where(char.IsDigit).ToArray());

        if (digitsOnly != text)
        {
            CountEntry.Text = digitsOnly;
            return;
        }

        if (string.IsNullOrEmpty(digitsOnly))
        {
            _count = 0;
        }
        else if (int.TryParse(digitsOnly, out int value))
        {
            _count = value;
        }

        SaveCount();
        UpdateTotal();
    }

    private void SaveCount()
    {
        _calculation.SetCount(_denomination, _count);
    }

    private void UpdateDisplay()
    {
        CountEntry.Text = _count.ToString();
        UpdateTotal();
    }

    private void UpdateTotal()
    {
        long total = (long)_denomination * _count;

        TotalLabel.Text = $"Сумма: {total:N0} ₽";
    }

    private void BackButton_Clicked(object sender, EventArgs e)
    {
        Application.Current!.Windows[0].Page =
            new CashTypePage(_calculation);
    }

    private void SaveButton_Clicked(object sender, EventArgs e)
    {
        Application.Current!.Windows[0].Page =
            new CashTypePage(_calculation);
    }
}