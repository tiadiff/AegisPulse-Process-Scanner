namespace AegisPulse.Models;

public class ProcessReport
{
    public int ProcessId { get; set; }
    public string ProcessName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public string Sha256Hash { get; set; } = string.Empty;
    public bool IsSigned { get; set; }
    public bool IsValidSignature { get; set; }
    public RiskLevel Risk { get; set; }
}

public enum RiskLevel
{
    Unknown,
    Safe,
    Suspicious,
    Malicious
}
