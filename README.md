# TRUE

TRUE is a compact, dark Windows desktop workspace for writing and organizing Luau scripts.

## Current status

The first WPF interface foundation includes:
- Fixed-size custom window and title bar
- Compact left navigation
- Dashboard with version, update, project and developer information
- Luau text editor with line numbers
- Local open, save and clear actions
- Scripts and Settings pages
- Lightweight page transitions

## Requirements

- Windows 10 or Windows 11
- .NET 8 SDK

## Build

Open `TRUE.sln` in Visual Studio 2022, or run:

```powershell
dotnet build TRUE.sln -c Release
```

## Roblox workflow

The current application is an interface and local editor foundation. It does not inject into, attach to, or execute code inside the Roblox game client. Future Roblox integration should use supported Roblox Studio workflows, such as a Studio plugin or other documented interfaces.

Developer: FlazionX
