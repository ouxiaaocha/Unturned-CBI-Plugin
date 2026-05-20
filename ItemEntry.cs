using SDG.Unturned;
using System;

namespace CBI
{
    [Serializable]
    public class ItemEntry
    {
        public ushort Id;
        public byte Amount;
        public byte Quality;

        // item.state 存 Base64
        public string StateB64;

        public byte X;
        public byte Y;
        public byte Rot;

        public static ItemEntry FromJar(ItemJar jar)
        {
            return new ItemEntry
            {
                Id = jar.item.id,
                Amount = jar.item.amount,
                Quality = jar.item.quality,
                StateB64 = jar.item.state != null ? Convert.ToBase64String(jar.item.state) : "",
                X = jar.x,
                Y = jar.y,
                Rot = jar.rot
            };
        }

        public Item ToItemFixed(byte amount, byte quality)
        {
            byte[] state = null;

            if (!string.IsNullOrEmpty(StateB64))
            {
                try { state = Convert.FromBase64String(StateB64); }
                catch { state = null; }
            }

            // state 不合法就置空（更安全）
            return new Item(Id, amount, quality, state);
        }
    }
}
