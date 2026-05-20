using SDG.Unturned;
using System.Threading;

namespace CBI
{
    public class PlayerVaultSession
    {
        // 存档用 key，例如 default_1
        public string VaultKey;

        // 聊天显示名
        public string VaultNameForChat;

        // 编号仓库
        public int VaultIndex;

        public byte Page;
        public byte Width;
        public byte Height;

        public Items Items;

        public VaultSnapshot LastSnapshot;
        public int DebounceMs;
        public Timer DebounceTimer;
        public SDG.Unturned.StateUpdated StateUpdatedHandler;

        public readonly object SaveLock = new object();
    }
}
