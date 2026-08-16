namespace Senokos.Models;

public class Calculation
{
    public int Id { get; set; }

    public int CurrencyId { get; set; }

    public string Name { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }
}