using PlayerRelated;
using UnityEngine;

namespace InventorySystem
{
    [CreateAssetMenu(fileName = "HealingPotion", menuName = "Inventory/HealingPotion")]
    public class HealingPotion : InventoryItem
    {
        public int HealAmount = 10;

        public override string Description { get => base.Description + "\nDo you really need description for this item?"; set => base.Description = value; }
        public override void Use()
        {
            base.Use();

            Object.FindFirstObjectByType<Player>().GetComponent<HealthComponent>().GetHealth(HealAmount);
        }
    }
}