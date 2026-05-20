using Rocket.API;
using System.Collections.Generic;
using UnityEngine;

namespace CBI
{
    public class CBIConfiguration : IRocketPluginConfiguration
    {
        public string ChatPrefix;
        public Color ChatColor;

        // 聊天头像URL：为空则不使用
        public string ChatAvatarURL;

        public int SaveDebounceMs;

        public List<VaultDefinition> Vaults;

        // 文本模板（服主可改）
        public string MsgOpenVault;         // {VAULT} {INDEX} {MAX} {W} {H} {USED} {CAPACITY} {SKIPPED}
        public string MsgCloseVault;        // {VAULT} {INDEX} {COUNT}
        public string MsgIndexOutOfRange;   // {MAX}
        public string MsgNoVaultAvailable;

        public void LoadDefaults()
        {
            ChatPrefix = "[云背包]";
            ChatColor = Color.cyan;

            // 默认不使用头像
            ChatAvatarURL = "";

            SaveDebounceMs = 800;

            Vaults = new List<VaultDefinition>
            {
                new VaultDefinition
                {
                    Name = "default",
                    Permission = "cbi.vault.default",
                    Width = 50,
                    Height = 20,
                    Page = 7,
                    MaxVaults = 2
                },
                new VaultDefinition
                {
                    Name = "vip",
                    Permission = "cbi.vault.vip",
                    Width = 50,
                    Height = 20,
                    Page = 7,
                    MaxVaults = 5
                }
            };

            MsgOpenVault = "已打开{VAULT}。（{INDEX}号仓库 / 共{MAX}个）（存储大小:{W}*{H}）";
            MsgCloseVault = "成功保存{VAULT}（{INDEX}号仓库）。共存储{COUNT}件物品！";

            MsgIndexOutOfRange = "仓库编号无效。你最多可用 {MAX} 个仓库。用法：/cbi 或 /cbi <编号>";
            MsgNoVaultAvailable = "你没有任何可用仓库权限。";
        }
    }
}
