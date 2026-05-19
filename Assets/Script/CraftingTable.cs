using UnityEngine;
using System.Collections.Generic;

public class CraftingTable : MonoBehaviour
{
    [Header("Craft Settings")]
    public List<string> requiredItemNames;   // 필요한 아이템 이름들
    public GameObject craftedObject;          // 제작 완료 시 활성화할 오브젝트

    [Header("One Time Craft")]
    public bool crafted = false;              // 이미 제작했는지

    public bool CanCraft(InventorySystem inventory)
    {
        if (crafted) return false;

        foreach (string itemName in requiredItemNames)
        {
            bool found = false;

            foreach (ItemData item in inventory.inventory)
            {
                if (item != null && item.itemName == itemName)
                {
                    found = true;
                    break;
                }
            }

            if (!found)
                return false;
        }

        return true;
    }

    public bool IsCrafted()
    {
        return crafted;
    }

    public void Craft(InventorySystem inventory)
    {
        if (crafted) return;

        foreach (string itemName in requiredItemNames)
        {
            for (int i = 0; i < inventory.inventory.Count; i++)
            {
                if (inventory.inventory[i] != null &&
                    inventory.inventory[i].itemName == itemName)
                {
                    inventory.inventory[i] = null;

                    if (i < inventory.slots.Length)
                        inventory.slots[i].UpdateSlotUI();

                    break;
                }
            }
        }

        if (craftedObject != null)
            craftedObject.SetActive(true);

        crafted = true;
    }
}
