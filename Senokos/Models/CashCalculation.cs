namespace Senokos.Models;

public class CashCalculation
{
    public string Name { get; set; } = string.Empty;

    public Dictionary<int, int> Bills { get; } = new();

    public long Total =>
        Bills.Sum(x => (long)x.Key * x.Value);

    public int GetCount(int denomination)
    {
        return Bills.TryGetValue(denomination, out int count)
            ? count
            : 0;
    }

    public void SetCount(int denomination, int count)
    {
        if (count <= 0)
        {
            Bills.Remove(denomination);
        }
        else
        {
            Bills[denomination] = count;
        }
    }
}