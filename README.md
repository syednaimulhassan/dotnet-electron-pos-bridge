# .NET 8 + Electron.js Cross-Platform POS Bridge

[![CI](https://github.com/syednaimulhassan/dotnet-electron-pos-bridge/actions/workflows/ci.yml/badge.svg)](https://github.com/syednaimulhassan/dotnet-electron-pos-bridge/actions/workflows/ci.yml)
[![C#](https://img.shields.io/badge/C%23-.NET%208-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![Electron.js](https://img.shields.io/badge/Desktop-Electron.js-47848F?logo=electron&logoColor=white)](https://www.electronjs.org/)
[![Architecture](https://img.shields.io/badge/Pattern-Clean%20Architecture-0F766E)](#architecture)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)

A reference hybrid architecture combining a **C# (.NET 8) Clean Architecture API** with a secure **Electron.js Desktop POS Bridge** for offline-first retail checkout, idempotent invoice synchronization, and silent ESC/POS thermal receipt printing.

---

## Architecture

```mermaid
flowchart LR
    UI["POS Renderer UI (Vue / Web)"] -->|contextBridge IPC| Main["Electron Main Process (main.js)"]
    Main -->|Silent Print| Printer["80mm / 58mm Thermal Printer"]
    Main -->|Idempotent HTTPS Sync| API["C# ASP.NET Core 8 API"]
    API --> Service["InvoiceSyncService (Deduplication & Validation)"]
    Service --> Store["Tenant Store Ledger / DB"]
```

### Engineering Highlights
- **Idempotent Offline POS Sync (C# / .NET 8)**: Uses client-generated `IdempotencyKey` GUIDs so retried offline receipts never create duplicate invoices or double-deduct stock.
- **Hardened Electron Security**: `contextIsolation: true`, `nodeIntegration: false`, and strict `preload.js` `contextBridge` whitelisting.
- **Silent Thermal Receipt Printing**: Dedicated IPC channel (`pos:print-receipt`) for zero-dialog 80mm thermal receipt output.
- **Clean Separation**: Domain entities, application services, and HTTP transport layers are decoupled and testable.

---

## Project Structure

```text
backend-dotnet/
├── PosBridge.Api.csproj
├── Program.cs                              # ASP.NET Core 8 Minimal API endpoints
├── Domain/
│   └── Entities/PosInvoice.cs              # Immutable domain model & invariant validation
└── Application/
    └── Services/InvoiceSyncService.cs      # Idempotent offline invoice sync service

desktop-electron/
├── package.json
├── main.js                                 # Secure BrowserWindow + IPC thermal print bridge
└── preload.js                              # Whitelisted contextBridge API
```

---
# Run .NET 8 API
dotnet run --project backend-dotnet/PosBridge.Api.csproj

# Run Electron Desktop POS Bridge
cd desktop-electron && npm install && npm start


## Author

**Syed Naim Ul Hassan** — Full-Stack Software Engineer & ERP Architect at [NSM Limited](https://nsmlimited.com)  
GitHub: [@syednaimulhassan](https://github.com/syednaimulhassan)
