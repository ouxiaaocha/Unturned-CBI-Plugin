<div align="center">

# CBI 云背包

![Unturned](https://img.shields.io/badge/Game-Unturned-FF6B00?style=for-the-badge&logo=steam&logoColor=white)
![Rocket](https://img.shields.io/badge/Framework-RocketMod-FF4747?style=for-the-badge)
![.NET](https://img.shields.io/badge/.NET-4.8-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![License](https://img.shields.io/badge/License-MIT-green?style=for-the-badge)
![Release](https://img.shields.io/github/v/release/ouxiaaocha/Unturned-CBI-Plugin?style=for-the-badge&color=blue)

**Unturned 服务器虚拟云存储插件，支持多仓库、权限组与自动保存。**

基于 RocketMod 框架，为玩家提供可扩展的虚拟背包（云仓库），  
采用 JSON 持久化存储，防抖自动保存，精细权限控制。

</div>

---

## 功能特性

- **云仓库** — 独立于游戏内容器的虚拟存储，随时随地通过命令访问
- **多仓库系统** — 玩家可拥有多个编号仓库（如 `/cbi 1`、`/cbi 2`）
- **权限组** — 为不同权限组配置不同的仓库尺寸和数量上限
- **MOD 物品支持** — 完美兼容模组物品，物品状态通过 Base64 完整保存
- **自动保存** — 物品变动时触发防抖保存，崩溃不丢档
- **原子写入** — 采用临时文件 + 替换模式，防止保存中断导致数据损坏
- **聊天头像** — 支持自定义聊天消息头像 URL
- **消息可配置** — 所有玩家可见的提示文本均可自定义

## 运行环境

| 项目 | 要求 |
| --- | --- |
| 游戏服务端 | Unturned Dedicated Server |
| 插件框架 | RocketMod / Rocket.Unturned |
| 目标框架 | .NET Framework 4.8 |
| 持久化方式 | 服务器本地 JSON 文件 |

## 安装方法

1. 从 [Releases](https://github.com/ouxiaaocha/Unturned-CBI-Plugin/releases) 下载最新版本
2. 将 `基佬云背包2.0.dll` 放入 `Servers/<服务器名>/Rocket/Plugins/` 目录
3. 重启服务器，配置文件将自动生成

插件 DLL 的默认目标位置为：

```text
Servers/<服务器名>/Rocket/Plugins/基佬云背包2.0.dll
```

## 命令

| 命令 | 说明 |
|------|------|
| `/cbi` | 打开1号仓库（默认） |
| `/cbi <编号>` | 打开指定编号仓库 |

## 权限

| 权限 | 说明 |
|------|------|
| `cbi.use` | 允许使用 `/cbi` 命令 |
| `cbi.vault.default` | 默认仓库组权限 |
| `cbi.vault.vip` | VIP 仓库组权限 |

玩家自动使用其拥有的**最高级别**权限组配置。

## 配置说明

> 配置文件：`CBIPlugin.configuration.xml`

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

### 消息占位符

| 占位符 | 说明 |
|--------|------|
| `{VAULT}` | 仓库显示名称 |
| `{INDEX}` | 当前仓库编号 |
| `{MAX}` | 玩家最大仓库数量 |
| `{W}` / `{H}` | 仓库网格尺寸 |
| `{USED}` | 已存储物品数 |
| `{CAPACITY}` | 总容量格数 |
| `{SKIPPED}` | 加载时跳过的物品数 |

## 构建

```bash
# 克隆
git clone https://github.com/ouxiaaocha/Unturned-CBI-Plugin.git
cd Unturned-CBI-Plugin

# 构建
dotnet build -c Release

# 输出路径
# bin/Release/net48/基佬云背包2.0.dll
```

**环境要求：** .NET Framework 4.8 SDK

## 数据存储

玩家仓库数据以 JSON 格式存储在 `Vaults/` 目录（与插件配置同级）。  
每个玩家一个文件（`<steamid>.json`），内部按 `<权限组>_<编号>` 为 key 存储各仓库数据。

重装插件、迁移服务器或调整存储目录时，备份窗口为服务器停止后，备份范围为整个 `Vaults/` 目录。插件保存时使用临时文件替换原文件；运行期间手动覆盖玩家 JSON 可能被后续自动保存覆盖。

> 许可证状态：README 当前标注 MIT，但仓库尚未包含 LICENSE 文件；在许可证得到仓库所有者确认前，不据此新增授权文件。

---

<div align="center">

**专为 Unturned 社区精心打造。**

</div>
