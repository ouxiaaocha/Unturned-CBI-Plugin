namespace CBI
{
    public class VaultDefinition
    {
        // 这一组配置的名称（用于存档key，不影响玩家命令）
        public string Name;

        // 打开该组仓库需要的权限
        public string Permission;

        // 仓库尺寸
        public int Width;
        public int Height;

        // storage page（通常 7）
        public byte Page = 7;

        // 该权限组允许的”编号仓库数量”
        // 例如：default=2，vip=5
        public int MaxVaults = 2;
    }
}
