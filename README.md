# TRUE

A compact, dark Luau editor for Windows with a custom WPF interface.

## Current status

The initial development build includes:
- Fixed-size custom window and title bar
- Compact left navigation
- Dashboard with version and developer information
- Luau editor powered by AvalonEdit
- Open, save, and clear local script files
- Lightweight page transitions
- Minimal dark theme with restrained grey dividers

## Build

Requirements: Windows 10/11 and .NET 8 SDK.

```powershell
dotnet restore TRUE/TRUE.csproj
dotnet build TRUE/TRUE.csproj -c Release
dotnet run --project TRUE/TRUE.csproj
```

## Roblox workflow

TRUE currently edits and manages local Luau files. It does not inject code into the Roblox client or bypass Roblox protections. Any future execution feature will use an explicitly supported Roblox Studio integration, such as a Studio plugin.

Developer: FlazionX
