using System.Security.Cryptography.X509Certificates;

namespace AegisPulse;

public static class SignatureVerifier
{
    public static (bool isSigned, bool isValid) VerifySignature(string filePath)
    {
        try
        {
            if (!File.Exists(filePath))
                return (false, false);

            // Tenta di estrarre il certificato Authenticode dal file.
            // Se fallisce, lancia un'eccezione (CryptographicException)
            var cert = X509Certificate.CreateFromSignedFile(filePath);
            
            if (cert != null)
            {
                // Abbiamo un certificato. Verifichiamo se è valido tramite la classe X509Certificate2 (che offre più funzionalità)
                var cert2 = new X509Certificate2(cert);
                
                // .Verify() controlla la validità della catena di certificati e verifica che la firma sia affidabile
                bool isValid = cert2.Verify();
                
                return (true, isValid);
            }

            return (false, false);
        }
        catch (System.Security.Cryptography.CryptographicException)
        {
            // Nessuna firma o file non valido
            return (false, false);
        }
        catch
        {
            return (false, false);
        }
    }
}
