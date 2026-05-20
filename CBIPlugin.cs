using Rocket.Core.Plugins;
using Rocket.Unturned;
using Rocket.Unturned.Player;
using SDG.Unturned;
using Steamworks;
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using RLogger = Rocket.Core.Logging.Logger;

namespace CBI
{
    public class CBIPlugin : RocketPlugin<CBIConfiguration>
    {
        public static CBIPlugin Instance { get; private set; }
        public VaultStore Store { get; private set; }

        internal readonly Dictionary<ulong, PlayerVaultSession> Sessions = new Dictionary<ulong, PlayerVaultSession>();

        protected override void Load()
        {
            Instance = this;

            // 用”配置文件所在目录”作为数据目录（Vaults、说明文件都在这里）
            string dataDir = GetDataDirectory();
            Store = new VaultStore(dataDir);

            ManualWriter.EnsureManualXml(dataDir, Configuration.Instance);

            Rocket.Unturned.Events.UnturnedPlayerEvents.OnPlayerUpdateGesture += OnPlayerUpdateGesture;
            U.Events.OnPlayerDisconnected += OnPlayerDisconnected;

            RLogger.Log($"[CBI] Loaded. DataDir: {dataDir}");
            RLogger.Log("插件制作人：欧小茶");
            RLogger.Log("联系方式：QQ56896686 56896686@QQ.COM");
            RLogger.Log("插件已成功加载!!!");
        }

        protected override void Unload()
        {
            Rocket.Unturned.Events.UnturnedPlayerEvents.OnPlayerUpdateGesture -= OnPlayerUpdateGesture;
            U.Events.OnPlayerDisconnected -= OnPlayerDisconnected;

            var ids = new List<ulong>(Sessions.Keys);
            foreach (var id in ids)
            {
                try { SaveAndCloseSilent(id); } catch { }
            }
            Sessions.Clear();

            Store = null;
            Instance = null;

            RLogger.Log("[CBI] Unloaded");
        }

        /// <summary>
        /// Rocket 插件目录（通常就是 *.configuration.xml 所在目录）
        /// </summary>
        private string GetDataDirectory()
        {
            try
            {
                var dir = this.Directory;
                if (!string.IsNullOrEmpty(dir))
                {
                    System.IO.Directory.CreateDirectory(dir);
                    return dir;
                }
            }
            catch
            {
                // fallback 到 dll 目录
            }

            return Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
        }

        // 统一发聊天：支持配置头像 URL；为空则不使用头像
        public void Say(UnturnedPlayer player, string message, Color? color = null)
        {
            if (player == null) return;

            var cfg = Configuration.Instance;
            var c = color ?? cfg.ChatColor;
            var icon = cfg.ChatAvatarURL ?? "";

            // 不使用头像：走 Rocket 的 Say（最稳）
            if (string.IsNullOrEmpty(icon))
            {
                Rocket.Unturned.Chat.UnturnedChat.Say(player, message, c);
                return;
            }

            // 使用头像：走 Unturned 原生 ChatManager（必须主线程）
            try
            {
                SteamPlayer toPlayer = null;
                if (player.Player != null && player.Player.channel != null)
                    toPlayer = player.Player.channel.owner;

                if (toPlayer == null)
                {
                    Rocket.Unturned.Chat.UnturnedChat.Say(player, message, c);
                    return;
                }

                ChatManager.serverSendMessage(
                    message,
                    c,
                    null,              // fromPlayer: null => 服务器
                    toPlayer,
                    EChatMode.SAY,
                    icon,
                    true
                );
            }
            catch
            {
                // 兜底
                Rocket.Unturned.Chat.UnturnedChat.Say(player, message, c);
            }
        }

        private void OnPlayerDisconnected(UnturnedPlayer player)
        {
            SaveAndCloseSilent(player.CSteamID.m_SteamID);
        }

        private void OnPlayerUpdateGesture(UnturnedPlayer player, Rocket.Unturned.Events.UnturnedPlayerEvents.PlayerGesture gesture)
        {
            if (gesture != Rocket.Unturned.Events.UnturnedPlayerEvents.PlayerGesture.InventoryClose)
                return;

            var steamId = player.CSteamID.m_SteamID;
            if (!Sessions.TryGetValue(steamId, out var session))
                return;

            SaveAndNotifyClose(player, session);
            Sessions.Remove(steamId);
        }

        /// <summary>
        /// 打开指定”权限组+编号”的仓库
        /// </summary>
        public void OpenVault(UnturnedPlayer player, VaultDefinition group, int index, int maxVaults)
        {
            var steamId = player.CSteamID.m_SteamID;

            if (Sessions.TryGetValue(steamId, out var existing))
            {
                SaveAndNotifyClose(player, existing);
                Sessions.Remove(steamId);
            }

            string vaultKey = $"{group.Name}_{index}";

            var snapshot = Store.LoadVault(steamId, vaultKey);

            var items = new Items(group.Page);
            items.resize(
                (byte)Mathf.Clamp(group.Width, 1, 255),
                (byte)Mathf.Clamp(group.Height, 1, 255)
            );

            var (loaded, skipped) = snapshot.ApplyToItemsSafe(items);

            var session = new PlayerVaultSession
            {
                VaultKey = vaultKey,
                VaultNameForChat = "云背包",
                VaultIndex = index,

                Page = group.Page,
                Width = items.width,
                Height = items.height,
                Items = items,
                DebounceMs = Configuration.Instance.SaveDebounceMs <= 0 ? 800 : Configuration.Instance.SaveDebounceMs
            };

            session.LastSnapshot = VaultSnapshot.FromItems(items);

            // 自动保存（防抖）
            SDG.Unturned.StateUpdated handler = null;
            handler = () =>
            {
                try
                {
                    lock (session.SaveLock)
                    {
                        session.LastSnapshot = VaultSnapshot.FromItems(items);

                        if (session.DebounceTimer == null)
                        {
                            session.DebounceTimer = new Timer(_ =>
                            {
                                DebouncedSave(steamId, session);
                            }, null, session.DebounceMs, Timeout.Infinite);
                        }
                        else
                        {
                            session.DebounceTimer.Change(session.DebounceMs, Timeout.Infinite);
                        }
                    }
                }
                catch (Exception ex)
                {
                    RLogger.LogError($"[CBI] Snapshot failed: {ex}");
                }
            };
            session.StateUpdatedHandler = handler;
            items.onStateUpdated += handler;

            player.Player.inventory.updateItems(group.Page, items);
            player.Player.inventory.sendStorage();

            Sessions[steamId] = session;

            int capacity = items.width * items.height;
            int used = items.items.Count;

            string msg = FormatText(Configuration.Instance.MsgOpenVault,
                ("{VAULT}", session.VaultNameForChat),
                ("{INDEX}", index.ToString()),
                ("{MAX}", maxVaults.ToString()),
                ("{W}", items.width.ToString()),
                ("{H}", items.height.ToString()),
                ("{USED}", used.ToString()),
                ("{CAPACITY}", capacity.ToString()),
                ("{SKIPPED}", skipped.ToString())
            );

            Say(player, $"{Configuration.Instance.ChatPrefix} {msg}");
        }

        private void DebouncedSave(ulong steamId, PlayerVaultSession session)
        {
            try
            {
                VaultSnapshot snap;
                lock (session.SaveLock)
                {
                    snap = session.LastSnapshot;
                }

                Store.SaveVault(steamId, session.VaultKey, snap);
            }
            catch (Exception ex)
            {
                RLogger.LogError($"[CBI] DebouncedSave failed: {ex}");
            }
        }

        private void SaveAndNotifyClose(UnturnedPlayer player, PlayerVaultSession session)
        {
            try
            {
                var steamId = player.CSteamID.m_SteamID;

                VaultSnapshot snap;
                lock (session.SaveLock)
                {
                    snap = VaultSnapshot.FromItems(session.Items);
                    session.LastSnapshot = snap;
                }

                Task.Run(() =>
                {
                    try { Store.SaveVault(steamId, session.VaultKey, snap); }
                    catch (Exception ex) { RLogger.LogError($"[CBI] Close save async failed: {ex}"); }
                });

                int count = snap.CountItems();

                string msg = FormatText(Configuration.Instance.MsgCloseVault,
                    ("{VAULT}", session.VaultNameForChat),
                    ("{INDEX}", session.VaultIndex.ToString()),
                    ("{COUNT}", count.ToString())
                );

                Say(player, $"{Configuration.Instance.ChatPrefix} {msg}");

                if (session.StateUpdatedHandler != null)
                    session.Items.onStateUpdated -= session.StateUpdatedHandler;

                lock (session.SaveLock)
                {
                    session.DebounceTimer?.Dispose();
                    session.DebounceTimer = null;
                }
            }
            catch (Exception ex)
            {
                RLogger.LogError($"[CBI] Save on close failed: {ex}");
                Say(player, $"{Configuration.Instance.ChatPrefix} 保存仓库失败，请联系管理员。", Color.red);
            }
        }

        private void SaveAndCloseSilent(ulong steamId)
        {
            if (!Sessions.TryGetValue(steamId, out var session))
                return;

            try
            {
                VaultSnapshot snap;
                lock (session.SaveLock)
                {
                    snap = VaultSnapshot.FromItems(session.Items);
                    session.LastSnapshot = snap;
                }

                Task.Run(() =>
                {
                    try { Store.SaveVault(steamId, session.VaultKey, snap); }
                    catch (Exception ex) { RLogger.LogError($"[CBI] Silent save async failed: {ex}"); }
                });

                if (session.StateUpdatedHandler != null)
                    session.Items.onStateUpdated -= session.StateUpdatedHandler;

                lock (session.SaveLock)
                {
                    session.DebounceTimer?.Dispose();
                    session.DebounceTimer = null;
                }
            }
            catch (Exception ex)
            {
                RLogger.LogError($"[CBI] Silent save failed: {ex}");
            }

            Sessions.Remove(steamId);
        }

        private static string FormatText(string template, params (string key, string value)[] pairs)
        {
            if (string.IsNullOrEmpty(template)) return "";
            string result = template;
            for (int i = 0; i < pairs.Length; i++)
                result = result.Replace(pairs[i].key, pairs[i].value ?? "");
            return result;
        }
    }
}
