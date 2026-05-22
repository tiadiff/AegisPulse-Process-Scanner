# 🛡️ AegisPulse

[![Platform](https://img.shields.io/badge/Platform-Windows-blue.svg?style=flat-square)](https://dotnet.microsoft.com/download)
[![Framework](https://img.shields.io/badge/.NET-8.0--windows-purple.svg?style=flat-square)](https://dotnet.microsoft.com/download)
[![UI](https://img.shields.io/badge/UI-WPF%20(Dark%20Mode)-orange.svg?style=flat-square)](#)
[![License](https://img.shields.io/badge/License-MIT-green.svg?style=flat-square)](LICENSE)

**AegisPulse** is a native Windows desktop application designed to perform real-time security scans on active system processes. Combining rapid local digital signature analysis with deep Microsoft Defender security checks, it delivers a modern, cozy, and ultra-responsive process threat scanner with zero cloud dependencies or API keys.

---

## ✨ Key Features

- **Cozy & Juicy Dark Mode Dashboard**: A beautifully designed WPF interface styled with sleek card components, smooth hover transitions, and colored status rows.
- **Authenticode Signature Verification**: Locally analyzes digital signatures (`System.Security.Cryptography.X509Certificates`) to instantly trust signed processes.
- **Local Microsoft Defender Integration**: Seamlessly leverages the local Windows Defender engine (`MpCmdRun.exe`) to scan unsigned or suspicious process executables.
- **JSON-Based Caching Layer**: Includes a lightweight local cache (`cache.json`) to skip rescanning known binaries, making subsequent scans blazing fast.
- **Zero Config Setup**: Completely open-source friendly. No registration, no subscription, and no API keys required. Ready to run out of the box!

---

## 🛠️ How It Works

AegisPulse implements a tiered scanning pipeline optimized for speed and accuracy:

```mermaid
graph TD
    A[Start Scan] --> B[Retrieve Active Processes]
    B --> C{Process Idle/System?}
    C -- Yes --> D[Skip]
    C -- No --> E{Verify Digital Signature}
    E -- Signed & Valid --> F[Mark as Safe]
    E -- Unsigned/Invalid --> G{Check Local Cache?}
    G -- Found --> H[Apply Cached Risk Level]
    G -- Not Found --> I{Is Windows Defender Available?}
    I -- Yes --> J[Scan with Microsoft Defender]
    I -- No --> K[Mark as Suspicious]
    J -- Threat Detected --> L[Mark as Threat / Malicious]
    J -- Clean --> M[Mark as Safe & Update Cache]
```

1. **Active Process Extraction**: Scans all active processes running in user space.
2. **Authenticode Filter**: Processes from trusted issuers (like Microsoft, Google, etc.) with valid signatures are instantly validated as **Safe**.
3. **Caching Layer**: If a process is unsigned, AegisPulse computes its SHA-256 hash and checks `cache.json`.
4. **Microsoft Defender Deep Scan**: If the binary is unknown, it's analyzed locally using the native Windows Defender command-line utility.

---

## 🚀 Getting Started

### Prerequisites
- **Windows OS** (WPF is a native Windows UI technology)
- **.NET 8.0 SDK** or higher installed ([Download .NET 8.0](https://dotnet.microsoft.com/download))
- **Windows Defender** (installed and enabled by default on Windows)

### Installation & Run

1. Clone this repository:
   ```bash
   git clone https://github.com/your-username/aegispulse.git
   cd aegispulse
   ```

2. Build and run the project:
   ```bash
   dotnet run
   ```

3. The AegisPulse GUI will open immediately. Click **Avvia Scansione** to perform a complete system process scan.

---

## 💻 Tech Stack

- **Frontend**: WPF (XAML) for custom visual styles, colors, and responsive control layouts.
- **Language**: C# 12 (.NET 8.0)
- **Security Checkers**:
  - `System.Security.Cryptography.X509Certificates` for native Authenticode validation.
  - `System.Diagnostics.Process` to invoke `MpCmdRun.exe` (Microsoft Defender) securely in the background.
- **Cache Store**: Fast, lightweight JSON serialization.

---

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.
