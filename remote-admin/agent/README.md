# Windows 10 test agent

A transparent, console-only prototype. Prints computer name and OS; optionally sends HTTPS heartbeat every 30 seconds. **No remote control, background service, installation, or persistence.**

## Build and test on Windows 10

Install the official .NET 8 SDK, then run PowerShell from this directory:

```powershell
dotnet run
```

Without a configured server, it prints local device details and exits.

When a backend with authenticated POST /heartbeat exists, set these environment variables in the same PowerShell session:

```powershell
$env:REMOTE_ADMIN_HEARTBEAT_URL="https://YOUR-SERVER.example/api/heartbeat"
$env:REMOTE_ADMIN_AGENT_TOKEN="YOUR-DEVICE-TOKEN"
dotnet run
```

Use Ctrl+C to stop. Never commit real device tokens. Endpoint must use HTTPS. This is a development prototype, not a hardened production agent.
