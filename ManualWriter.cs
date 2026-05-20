using System;
using System.IO;
using System.Text;
using System.Xml;

namespace CBI
{
    public static class ManualWriter
    {
        private const string ManualFileName = "插件使用说明.xml";

        public static void EnsureManualXml(string configDir, CBIConfiguration cfg)
        {
            try
            {
                if (string.IsNullOrEmpty(configDir)) return;

                string path = Path.Combine(configDir, ManualFileName);
                if (File.Exists(path)) return;

                Directory.CreateDirectory(configDir);

                var settings = new XmlWriterSettings
                {
                    Indent = true,
                    Encoding = new UTF8Encoding(false)
                };

                using (var fs = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.Read))
                using (var xw = XmlWriter.Create(fs, settings))
                {
                    xw.WriteStartDocument();
                    xw.WriteStartElement("CBI_Manual");

                    Write(xw, "插件名称", "CBI 云背包（虚拟存储）");
                    Write(xw, "特色", "支持编号仓库（/cbi 默认1号，/cbi 2 打开2号）；权限组可配置仓库数量；支持 MOD 物品；自动保存（防抖）；原子写降低坏档风险。");

                    xw.WriteStartElement("命令");
                    Write(xw, "打开1号仓库", "/cbi");
                    Write(xw, "打开指定仓库", "/cbi <编号>  （例如 /cbi 2）");
                    xw.WriteEndElement();

                    xw.WriteStartElement("权限组配置");
                    Write(xw, "基础权限", "cbi.use  （允许使用 /cbi 命令）");
                    Write(xw, "说明", "配置文件 Vaults 节点中，每个 VaultDefinition 代表一个权限组：决定仓库尺寸与 MaxVaults（仓库数量上限）。玩家会自动使用自己拥有的“最高组”（MaxVaults 最大）。");
                    xw.WriteEndElement();

                    xw.WriteStartElement("VaultDefinition字段说明");
                    Write(xw, "Name", "权限组名称（用于存档key，如 default_1、vip_3）");
                    Write(xw, "Permission", "打开该权限组所需权限（如 cbi.vault.default / cbi.vault.vip）");
                    Write(xw, "Width/Height", "仓库尺寸（容量=Width*Height）");
                    Write(xw, "Page", "storage页（通常7）");
                    Write(xw, "MaxVaults", "该权限组允许的编号仓库数量（如 default=2, vip=5）");
                    xw.WriteEndElement();

                    xw.WriteStartElement("提示文本占位符");
                    Write(xw, "打开提示", "{VAULT} {INDEX} {MAX} {W} {H} {USED} {CAPACITY} {SKIPPED}");
                    Write(xw, "关闭提示", "{VAULT} {INDEX} {COUNT}");
                    xw.WriteEndElement();

                    xw.WriteStartElement("默认文本示例");
                    Write(xw, "打开提示默认", cfg != null ? cfg.MsgOpenVault : "");
                    Write(xw, "关闭提示默认", cfg != null ? cfg.MsgCloseVault : "");
                    xw.WriteEndElement();

                    xw.WriteStartElement("数据文件位置");
                    Write(xw, "说明", "Vaults 文件夹与 插件使用说明.xml 会生成在 *.configuration.xml 同一目录下。每个玩家一个JSON文件，内部按 default_1、default_2、vip_1... 等key存储。");
                    xw.WriteEndElement();

                    xw.WriteEndElement();
                    xw.WriteEndDocument();
                }
            }
            catch
            {
                // 生成失败不影响核心功能
            }
        }

        private static void Write(XmlWriter xw, string name, string value)
        {
            xw.WriteStartElement(name);
            xw.WriteString(value ?? "");
            xw.WriteEndElement();
        }
    }
}
