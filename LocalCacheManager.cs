using System.Text.Json;
using AegisPulse.Models;

namespace AegisPulse;

public class LocalCacheManager
{
    private readonly string _cachePath;
    
    // Dizionario: Hash -> RiskLevel
    private Dictionary<string, RiskLevel> _cache = new();

    public LocalCacheManager(string cachePath = "cache.json")
    {
        _cachePath = cachePath;
    }

    public void LoadCache()
    {
        if (!File.Exists(_cachePath))
        {
            SaveCache();
            return;
        }

        try
        {
            var json = File.ReadAllText(_cachePath);
            var cache = JsonSerializer.Deserialize<Dictionary<string, RiskLevel>>(json);
            if (cache != null)
            {
                _cache = cache;
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[!] Errore nel caricamento della cache: {ex.Message}");
        }
    }

    public void SaveCache()
    {
        try
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            var json = JsonSerializer.Serialize(_cache, options);
            File.WriteAllText(_cachePath, json);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[!] Errore nel salvataggio della cache: {ex.Message}");
        }
    }

    public bool TryGetRisk(string hash, out RiskLevel risk)
    {
        return _cache.TryGetValue(hash, out risk);
    }

    public void AddToCache(string hash, RiskLevel risk)
    {
        _cache[hash] = risk;
        SaveCache();
    }
}
