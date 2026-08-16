namespace Senokos.Models;

public class SavedCalculation
{
    public string Name { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public Dictionary<int, int> Bills { get; set; } = new();

    public long Total =>
        Bills.Sum(x => (long)x.Key * x.Value);
}