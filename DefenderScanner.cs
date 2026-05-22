using System.Diagnostics;

namespace AegisPulse;

public class DefenderScanner
{
    private readonly string _defenderPath;

    public DefenderScanner()
    {
        _defenderPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ProgramFiles), @"Windows Defender\MpCmdRun.exe");
    }

    public bool IsDefenderAvailable()
    {
        return File.Exists(_defenderPath);
    }

    /// <summary>
    /// Scans a file using Windows Defender.
    /// Returns true if the file is SAFE, false if it's MALICIOUS or suspicious.
    /// </summary>
    public bool ScanFile(string filePath)
    {
        if (!IsDefenderAvailable())
        {
            // Se Defender non c'è, non possiamo scansionare, assumiamo sconosciuto/sospetto (ma restituiamo true per non allarmare, o gestiamo diversamente).
            // Idealmente gestito a livello superiore. Per sicurezza diamo false o lanciamo eccezione.
            throw new FileNotFoundException("Windows Defender (MpCmdRun.exe) non trovato.");
        }

        var startInfo = new ProcessStartInfo
        {
            FileName = _defenderPath,
            Arguments = $"-Scan -ScanType 3 -File \"{filePath}\" -DisableRemediation",
            CreateNoWindow = true,
            UseShellExecute = false,
            RedirectStandardOutput = true,
            RedirectStandardError = true
        };

        try
        {
            using var process = Process.Start(startInfo);
            if (process != null)
            {
                process.WaitForExit();
                // MpCmdRun.exe restituisce 0 se non ci sono minacce
                // Restituisce 2 se ci sono minacce
                return process.ExitCode == 0;
            }
            return false;
        }
        catch
        {
            return false; // Errore nella scansione
        }
    }
}
