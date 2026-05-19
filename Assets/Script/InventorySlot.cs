using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class InventorySlot : MonoBehaviour, IPointerClickHandler
{
    public int slotIndex;
    public InventorySystem inventorySystem;
    public PlayerItemHolder itemHolder;

    [Header("ΩΩ∑‘ UI")]
    public Image iconImage;

    private void Awake()
    {
        if (iconImage == null)
            iconImage = GetComponentInChildren<Image>();
    }

    // ΩΩ∑‘ UI ∞ªΩ≈
    public void UpdateSlotUI()
    {
        if (inventorySystem == null || iconImage == null) return;

        ItemData item = inventorySystem.GetItem(slotIndex);
        if (item != null && item.icon != null)
        {
            iconImage.sprite = item.icon;
            iconImage.color = Color.white;
        }
        else
        {
            iconImage.sprite = inventorySystem.defaultBackground;
            iconImage.color = new Color(1f, 1f, 1f, 0f);
        }
    }

    // ΩΩ∑‘ ≈¨∏Ø Ω√
    public void OnPointerClick(PointerEventData eventData)
    {
        if (inventorySystem == null || itemHolder == null) return;

        ItemData item = inventorySystem.GetItem(slotIndex);
        if (item != null)
        {
            // æ¿ ø¿∫Í¡ß∆Æ ≈‰±€
            itemHolder.ToggleItem(item.itemName);
        }
    }
}
