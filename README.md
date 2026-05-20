<div align="center">

# CBI Cloud Backpack

![Unturned](https://img.shields.io/badge/Game-Unturned-FF6B00?style=for-the-badge&logo=steam&logoColor=white)
![Rocket](https://img.shields.io/badge/Framework-RocketMod-FF4747?style=for-the-badge)
![.NET](https://img.shields.io/badge/.NET-4.8-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![License](https://img.shields.io/badge/License-MIT-green?style=for-the-badge)
![Release](https://img.shields.io/github/v/release/ouxiaaocha/Unturned-CBI-Plugin?style=for-the-badge&color=blue)

**Virtual cloud storage system for Unturned servers with multi-vault support.**

A RocketMod plugin that provides players with expandable virtual backpacks (cloud vaults)  
backed by persistent JSON storage, auto-save with debounce, and granular permission control.

</div>

---

## Features

- **Cloud Vaults** — Virtual storage independent of in-game containers, accessible anywhere via command
- **Multi-Vault System** — Players can own multiple numbered vaults (e.g. `/cbi 1`, `/cbi 2`)
- **Permission Groups** — Configure different vault sizes and limits per permission group
- **MOD Item Support** — Fully compatible with modded items, state preserved via Base64
- **Auto-Save** — Debounced automatic saving on inventory changes, no data loss on crash
- **Atomic Writes** — Temp file + replace pattern prevents corruption from interrupted saves
- **Chat Avatar** — Optional custom avatar URL for server messages
- **i18n Ready** — All player-facing messages are configurable

## Installation

1. Download the latest release from [Releases](https://github.com/ouxiaaocha/Unturned-CBI-Plugin/releases)
2. Place `基佬云背包2.0.dll` into `Servers/<server>/Rocket/Plugins/`
3. Restart the server — configuration files will be generated automatically

## Commands

| Command | Description |
|---------|-------------|
| `/cbi` | Open vault #1 (default) |
| `/cbi <n>` | Open vault #n |

## Permissions

| Permission | Description |
|------------|-------------|
| `cbi.use` | Allows using the `/cbi` command |
| `cbi.vault.default` | Access to default vault group |
| `cbi.vault.vip` | Access to VIP vault group |

Players automatically use the **highest-tier group** they have permission for.

## Configuration

> Configuration file: `CBIPlugin.configuration.xml`

```xml
<Vaults>
  <VaultDefinition>
    <Name>default</Name>
    <Permission>cbi.vault.default</Permission>
    <Width>50</Width>
    <Height>20</Height>
    <Page>7</Page>
    <MaxVaults>2</MaxVaults>
  </VaultDefinition>
  <VaultDefinition>
    <Name>vip</Name>
    <Permission>cbi.vault.vip</Permission>
    <Width>50</Width>
    <Height>20</Height>
    <Page>7</Page>
    <MaxVaults>5</MaxVaults>
  </VaultDefinition>
</Vaults>
```

### Message Placeholders

| Placeholder | Description |
|-------------|-------------|
| `{VAULT}` | Vault display name |
| `{INDEX}` | Current vault number |
| `{MAX}` | Max vault count for player |
| `{W}` / `{H}` | Vault grid dimensions |
| `{USED}` | Items stored |
| `{CAPACITY}` | Total slots |
| `{SKIPPED}` | Items skipped on load |

## Building

```bash
# Clone
git clone https://github.com/ouxiaaocha/Unturned-CBI-Plugin.git
cd Unturned-CBI-Plugin

# Build
dotnet build -c Release

# Output
# bin/Release/net48/基佬云背包2.0.dll
```

**Requirements:** .NET Framework 4.8 SDK

## Data Storage

Player vault data is stored as JSON in the `Vaults/` directory (alongside the plugin config).  
Each player gets one file (`<steamid>.json`) containing all their vaults keyed by `<group>_<index>`.

---

<div align="center">

**Made with care for the Unturned community.**

</div>
