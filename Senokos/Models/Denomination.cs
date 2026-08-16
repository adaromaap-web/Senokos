namespace Senokos.Models;

public class Denomination
{
    public int Id { get; set; }

    public int CurrencyId { get; set; }

    public decimal Value { get; set; }

    public CashType Type { get; set; }

    public string ImagePath { get; set; } = string.Empty;
}