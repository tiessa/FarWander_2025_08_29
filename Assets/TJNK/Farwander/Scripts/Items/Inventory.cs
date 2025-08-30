using System.Collections.Generic;

namespace TJNK.Farwander.Items
{
    public class Inventory
    {
        public List<Item> Items = new();
        public Dictionary<EquipSlot, Item> Equipped = new();

        public void Add(Item it) => Items.Add(it);
        public bool Remove(Item it) => Items.Remove(it);

        public bool Equip(Item it)
        {
            if (it == null || it.Slot == EquipSlot.None) return false;
            Equipped[it.Slot] = it;
            Items.Remove(it);
            return true;
        }

        public bool Unequip(EquipSlot slot)
        {
            if (Equipped.TryGetValue(slot, out var it))
            {
                Items.Add(it);
                Equipped.Remove(slot);
                return true;
            }
            return false;
        }
    }
}
