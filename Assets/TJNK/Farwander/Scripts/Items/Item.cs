namespace TJNK.Farwander.Items
{
    public enum ItemType { Weapon, Armor, Consumable, SpellScroll, Ammo, Misc }
    public enum EquipSlot { None, MainHand, OffHand, Head, Chest, Hands, Legs, Feet }

    public class Item
    {
        public string Id;
        public string Name;
        public ItemType Type;
        public EquipSlot Slot;
        public int Power;
        public bool Usable;
        public string UseEffect; // e.g., "Heal:10", "Buff:STR:5"
        public string SpriteId;
    }
}
