using Rocket.API;
using Rocket.Unturned.Player;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace CBI.Commands
{
    public class CommandCBI : IRocketCommand
    {
        public AllowedCaller AllowedCaller => AllowedCaller.Player;
        public string Name => "cbi";
        public string Help => "Open cloud vault. Usage: /cbi [index]";
        public string Syntax => "/cbi [index]";
        public List<string> Aliases => new List<string> { "CBI" };

        // 只要能用 /cbi 命令即可（仓库数量权限由 Vaults 里的 Permission 控制）
        public List<string> Permissions => new List<string> { "cbi.use" };

        public void Execute(IRocketPlayer caller, string[] command)
        {
            var player = (UnturnedPlayer)caller;
            var cfg = CBIPlugin.Instance.Configuration.Instance;

            // 1) 解析编号：/cbi -> 1；/cbi 2 -> 2
            int index = 1;
            if (command != null && command.Length >= 1)
            {
                int parsed;
                if (int.TryParse(command[0], out parsed))
                    index = parsed;
            }
            if (index < 1) index = 1;

            // 2) 找到玩家可用的“最高权限组”（MaxVaults 最大）
            var availableGroups = (cfg.Vaults ?? new List<VaultDefinition>())
                .Where(v => v != null && Rocket.Core.R.Permissions.HasPermission(player, v.Permission))
                .OrderByDescending(v => v.MaxVaults)
                .ToList();

            if (availableGroups.Count == 0)
            {
                CBIPlugin.Instance.Say(player, $"{cfg.ChatPrefix} {cfg.MsgNoVaultAvailable}", Color.red);
                return;
            }

            var group = availableGroups[0];
            int max = group.MaxVaults <= 0 ? 1 : group.MaxVaults;

            // 3) 编号越界提示
            if (index > max)
            {
                string msg = (cfg.MsgIndexOutOfRange ?? "仓库编号无效。你最多可用 {MAX} 个仓库。用法：/cbi 或 /cbi <编号>")
                    .Replace("{MAX}", max.ToString());

                CBIPlugin.Instance.Say(player, $"{cfg.ChatPrefix} {msg}", Color.yellow);
                return;
            }

            // 4) 打开仓库
            CBIPlugin.Instance.OpenVault(player, group, index, max);
        }
    }
}
