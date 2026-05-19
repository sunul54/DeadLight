using System.Collections.Generic;
using UnityEngine;

public class InventorySystem : MonoBehaviour
{
    [Header("Inventory Settings")]
    public int maxItems = 12;
    public List<ItemData> inventory = new List<ItemData>();

    [Header("UI Settings")]
    public GameObject inventoryUI;
    public InventorySlot[] slots;
    public Sprite defaultBackground;

    [Header("Quest System")]
    public QuestSystem questSystem; // Inspector에서 연결

    private bool inventoryOpen = false;
    private int currentIndex = -1;

    void Start()
    {
        if (inventoryUI != null)
            inventoryUI.SetActive(false);

        // 슬롯 초기화
        for (int i = 0; i < slots.Length; i++)
        {
            slots[i].slotIndex = i;
            slots[i].inventorySystem = this;

            // 슬롯 기본 이미지 투명
            if (slots[i].iconImage != null)
                slots[i].iconImage.color = new Color(1f, 1f, 1f, 0f);

            slots[i].UpdateSlotUI();
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            inventoryOpen = !inventoryOpen;
            if (inventoryUI != null)
                inventoryUI.SetActive(inventoryOpen);

            Cursor.lockState = inventoryOpen ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = inventoryOpen;
        }
    }

    public ItemData GetItem(int index)
    {
        if (index >= 0 && index < inventory.Count)
            return inventory[index];
        return null;
    }

    public bool AddItem(ItemData data)
    {
        Debug.Log($"AddItem 호출됨: {data.itemName}");
        if (questSystem != null)
        {
            Debug.Log($"ProgressQuest 호출: {data.itemName}");
            questSystem.ProgressQuest(data.itemName);
        }
        // 슬롯에 빈 공간이 있는지 확인
        for (int i = 0; i < maxItems; i++)
        {
            if (inventory.Count <= i || inventory[i] == null)
            {
                if (inventory.Count <= i)
                    inventory.Add(data);
                else
                    inventory[i] = data;

                // 슬롯 UI 갱신
                if (i < slots.Length)
                    slots[i].UpdateSlotUI();

                // ⚡ 아이템이 인벤토리에 들어왔을 때 퀘스트 진행
                if (questSystem != null)
                {
                    // Inventory 안에 아이템이 추가될 때마다 ProgressQuest 호출
                    questSystem.ProgressQuest(data.itemName);
                }

                return true;
            }
        }

        Debug.LogWarning("인벤토리가 꽉 찼습니다.");
        return false;
    }


    public void UseItem(int index)
    {
        ItemData item = GetItem(index);
        if (item != null)
        {
            Debug.Log("사용한 아이템: " + item.itemName);
            currentIndex = index;
        }
    }

    public bool IsOpen()
    {
        return inventoryUI != null && inventoryUI.activeSelf;
    }

    public void SetOpen(bool open)
    {
        if (inventoryUI != null)
            inventoryUI.SetActive(open);
    }
}
