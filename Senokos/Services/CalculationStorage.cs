using System.Text.Json;
using Senokos.Models;

namespace Senokos.Services;

public class CalculationStorage
{
    private readonly string _filePath;

    public CalculationStorage()
    {
        _filePath = Path.Combine(
            FileSystem.Current.AppDataDirectory,
            "calculations.json");
    }

    public async Task<List<SavedCalculation>> GetAllAsync()
    {
        if (!File.Exists(_filePath))
        {
            return new List<SavedCalculation>();
        }

        try
        {
            string json = await File.ReadAllTextAsync(_filePath);

            return JsonSerializer.Deserialize<List<SavedCalculation>>(json)
                   ?? new List<SavedCalculation>();
        }
        catch
        {
            return new List<SavedCalculation>();
        }
    }

    public async Task SaveAsync(SavedCalculation calculation)
    {
        List<SavedCalculation> calculations = await GetAllAsync();

        calculations.Add(calculation);

        string json = JsonSerializer.Serialize(
            calculations,
            new JsonSerializerOptions
            {
                WriteIndented = true
            });

        await File.WriteAllTextAsync(_filePath, json);
    }

    public async Task DeleteAsync(SavedCalculation calculation)
    {
        List<SavedCalculation> calculations = await GetAllAsync();

        calculations.Remove(calculation);

        string json = JsonSerializer.Serialize(
            calculations,
            new JsonSerializerOptions
            {
                WriteIndented = true
            });

        await File.WriteAllTextAsync(_filePath, json);
    }
}