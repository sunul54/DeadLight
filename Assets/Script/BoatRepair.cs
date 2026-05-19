using UnityEngine;
using System.Collections.Generic;

public class BoatRepair : MonoBehaviour
{
    [Header("Repair Settings")]
    public string requiredItemName;          // 필요한 아이템 이름
    public bool repaired = false;             // 이미 수리했는지

    [Header("Disable Objects On Repair")]
    public List<GameObject> objectsToDisable; // 수리 완료 시 끌 오브젝트들

    public bool CanRepair(InventorySystem inventory)
    {
        if (repaired) return false;

        foreach (ItemData item in inventory.inventory)
        {
            if (item != null && item.itemName == requiredItemName)
                return true;
        }

        return false;
    }

    public void Repair(InventorySystem inventory)
    {
        if (repaired) return;

        // 아이템 제거
        for (int i = 0; i < inventory.inventory.Count; i++)
        {
            if (inventory.inventory[i] != null &&
                inventory.inventory[i].itemName == requiredItemName)
            {
                inventory.inventory[i] = null;

                if (i < inventory.slots.Length)
                    inventory.slots[i].UpdateSlotUI();

                break;
            }
        }

        // 지정한 오브젝트들 끄기
        foreach (GameObject obj in objectsToDisable)
        {
            if (obj != null)
                obj.SetActive(false);
        }

        repaired = true;
        Debug.Log("보트 수리 완료");
    }

    // 🔥 엔딩 스크립트에서 확인용
    public bool IsRepaired()
    {
        return repaired;
    }
}
