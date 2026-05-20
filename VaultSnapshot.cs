using SDG.Unturned;
using System;
using System.Collections.Generic;

namespace CBI
{
    [Serializable]
    public class VaultSnapshot
    {
        public List<ItemEntry> Items = new List<ItemEntry>();

        public int CountItems() => Items?.Count ?? 0;

        public static VaultSnapshot FromItems(Items items)
        {
            var snap = new VaultSnapshot();
            if (items == null) return snap;

            var list = items.items;
            for (int i = 0; i < list.Count; i++)
            {
                var jar = list[i];
                if (jar?.item == null) continue;
                snap.Items.Add(ItemEntry.FromJar(jar));
            }
            return snap;
        }

        /// <summary>
        /// 安全还原，返回：(loaded, skipped)
        /// skipped 包括：坐标越界、服务器无该物品资产、坏state/异常
        /// </summary>
        public (int loaded, int skipped) ApplyToItemsSafe(Items items)
        {
            if (items == null) return (0, 0);
            if (Items == null) Items = new List<ItemEntry>();

            items.clear();

            int loaded = 0;
            int skipped = 0;

            byte w = items.width;
            byte h = items.height;

            foreach (var e in Items)
            {
                try
                {
                    if (e.X >= w || e.Y >= h)
                    {
                        skipped++;
                        continue;
                    }

                    // 服务器是否存在该物品资产（避免发客户端后直接 unknown）
                    var asset = Assets.find(EAssetType.ITEM, e.Id) as ItemAsset;
                    if (asset == null)
                    {
                        skipped++;
                        continue;
                    }

                    // 修正 amount/quality
                    var amount = e.Amount == 0 ? (byte)1 : e.Amount;

                    // Unturned 质量一般 0-100
                    var quality = e.Quality > 100 ? (byte)100 : e.Quality;

                    var item = e.ToItemFixed(amount, quality);

                    items.addItem(e.X, e.Y, e.Rot, item);
                    loaded++;
                }
                catch
                {
                    skipped++;
                }
            }

            return (loaded, skipped);
        }
    }
}
