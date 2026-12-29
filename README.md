# DualSens Battery

A separate Windows tray companion for monitoring a Sony DualSense controller battery.

## First milestone — 0.1.0
- Compact dark interface concept.
- Windows notification-area icon and tray menu.
- Battery telemetry, connection detection, history graph and time estimate are being implemented next.

The UI intentionally displays unavailable values until real controller data is detected. No simulated battery percentage is shown.

## Build
Requires .NET 8 SDK on Windows.

```powershell
dotnet publish DualSensBattery/DualSensBattery.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```