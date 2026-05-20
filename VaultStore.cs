using Rocket.Core.Logging;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

namespace CBI
{
    public class VaultStore
    {
        private readonly string _vaultDir;
        private readonly ConcurrentDictionary<string, object> _fileLocks = new ConcurrentDictionary<string, object>();

        public VaultStore(string configDirectory)
        {
            _vaultDir = Path.Combine(configDirectory, "Vaults");
            Directory.CreateDirectory(_vaultDir);
        }

        private string GetPlayerFile(ulong steamId) => Path.Combine(_vaultDir, $"{steamId}.json");

        private object GetLock(string path) => _fileLocks.GetOrAdd(path, _ => new object());

        public VaultSnapshot LoadVault(ulong steamId, string vaultKey)
        {
            var file = GetPlayerFile(steamId);
            var l = GetLock(file);

            lock (l)
            {
                try
                {
                    if (!File.Exists(file))
                        return new VaultSnapshot();

                    var json = File.ReadAllText(file);
                    var dict = JsonConvert.DeserializeObject<Dictionary<string, VaultSnapshot>>(json)
                               ?? new Dictionary<string, VaultSnapshot>();

                    return (dict.TryGetValue(vaultKey, out var snap) && snap != null)
                        ? snap
                        : new VaultSnapshot();
                }
                catch (Exception ex)
                {
                    Logger.LogError($"[CBI] LoadVault failed: {ex}");
                    return new VaultSnapshot();
                }
            }
        }

        public void SaveVault(ulong steamId, string vaultKey, VaultSnapshot snapshot)
        {
            var file = GetPlayerFile(steamId);
            var l = GetLock(file);

            lock (l)
            {
                try
                {
                    Dictionary<string, VaultSnapshot> dict;

                    if (File.Exists(file))
                    {
                        var jsonOld = File.ReadAllText(file);
                        dict = JsonConvert.DeserializeObject<Dictionary<string, VaultSnapshot>>(jsonOld)
                               ?? new Dictionary<string, VaultSnapshot>();
                    }
                    else
                    {
                        dict = new Dictionary<string, VaultSnapshot>();
                    }

                    dict[vaultKey] = snapshot ?? new VaultSnapshot();

                    var json = JsonConvert.SerializeObject(dict, Formatting.Indented);

                    var tmp = file + ".tmp";
                    File.WriteAllText(tmp, json);

                    if (File.Exists(file))
                        File.Replace(tmp, file, null);
                    else
                        File.Move(tmp, file);
                }
                catch (Exception ex)
                {
                    Logger.LogError($"[CBI] SaveVault failed: {ex}");
                }
            }
        }
    }
}
