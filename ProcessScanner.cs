using System.Diagnostics;
using System.Security.Cryptography;
using AegisPulse.Models;

namespace AegisPulse;

public class ProcessScanner
{
    private readonly LocalCacheManager _cacheManager;
    private readonly DefenderScanner _defenderScanner;

    public ProcessScanner(LocalCacheManager cacheManager)
    {
        _cacheManager = cacheManager;
        _defenderScanner = new DefenderScanner();
    }

    public List<ProcessReport> ScanActiveProcesses()
    {
        var reports = new List<ProcessReport>();
        var processes = Process.GetProcesses();

        bool hasDefender = _defenderScanner.IsDefenderAvailable();
        if (!hasDefender)
        {
            // Loggare o avvisare in altro modo se necessario
        }

        foreach (var process in processes)
        {
            try
            {
                // Salta il processo idle e il processo di sistema
                if (process.Id == 0 || process.Id == 4) continue;

                var report = new ProcessReport
                {
                    ProcessId = process.Id,
                    ProcessName = process.ProcessName,
                    Risk = RiskLevel.Unknown
                };

                // Questo potrebbe lanciare Win32Exception se non abbiamo i permessi
                string? filePath = process.MainModule?.FileName;

                if (!string.IsNullOrEmpty(filePath) && File.Exists(filePath))
                {
                    report.FilePath = filePath;
                    
                    // 1. Calcolo Hash
                    report.Sha256Hash = CalculateSha256(filePath);

                    // 2. Controllo Firma Digitale (La facciamo subito perché è veloce e locale)
                    var (isSigned, isValid) = SignatureVerifier.VerifySignature(filePath);
                    report.IsSigned = isSigned;
                    report.IsValidSignature = isValid;

                    if (isValid)
                    {
                        report.Risk = RiskLevel.Safe; // File con firma valida considerati sicuri per risparmiare scansioni lente
                    }
                    else
                    {
                        // 3. Se non è firmato validamente, controlla Cache Locale (così evitiamo di richiamare Defender per lo stesso file)
                        if (_cacheManager.TryGetRisk(report.Sha256Hash, out RiskLevel cachedRisk))
                        {
                            report.Risk = cachedRisk;
                        }
                        else if (hasDefender)
                        {
                            // 4. Se non è in cache, usa Windows Defender
                            bool isSafe = _defenderScanner.ScanFile(filePath);
                            
                            report.Risk = isSafe ? RiskLevel.Safe : RiskLevel.Malicious;
                            
                            // Salva in cache
                            _cacheManager.AddToCache(report.Sha256Hash, report.Risk);
                        }
                        else
                        {
                             // Niente Defender e niente firma: sospetto
                             report.Risk = RiskLevel.Suspicious;
                        }
                    }
                }

                reports.Add(report);
            }
            catch (System.ComponentModel.Win32Exception)
            {
                // Accesso negato
            }
            catch (InvalidOperationException)
            {
                // Il processo terminato
            }
            catch (Exception)
            {
                 // Altri errori, ignoriamo
            }
        }

        return reports;
    }

    private string CalculateSha256(string filePath)
    {
        try
        {
            using var sha256 = SHA256.Create();
            using var stream = File.OpenRead(filePath);
            var hashBytes = sha256.ComputeHash(stream);
            return BitConverter.ToString(hashBytes).Replace("-", "").ToUpperInvariant();
        }
        catch
        {
            return "ERROR_CALCULATING_HASH";
        }
    }
}
