using UnityEngine;

public class CrosshairPickup : MonoBehaviour
{
    [Header("Pickup Settings")]
    public float pickupDistance = 3f;
    public InventorySystem inventorySystem;
    public Color highlightColor = Color.yellow;
    public float highlightScale = 1.2f;
    public float outlineWidth = 5f;

    private Transform highlightedItem = null;
    private Color originalColor;
    private Vector3 originalScale;
    private Outline itemOutline = null;

    void Update()
    {
        if (inventorySystem == null) return;

        Camera cam = Camera.main;
        if (cam == null) return;

        Ray ray = cam.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2));
        RaycastHit hit;

        // Raycast 체크
        if (Physics.Raycast(ray, out hit, pickupDistance) && hit.collider.CompareTag("Item"))
        {
            Debug.Log("아이템 감지: " + hit.collider.name); // ← 감지 확인용 로그

            ItemHolder holder = hit.collider.GetComponent<ItemHolder>();
            if (holder == null)
            {
                Debug.LogWarning("ItemHolder가 없습니다: " + hit.collider.name);
                return;
            }

            // 같은 아이템이면 초기화 안함
            if (highlightedItem != hit.collider.transform)
            {
                ClearHighlight();

                highlightedItem = hit.collider.transform;

                Renderer rend = highlightedItem.GetComponentInChildren<Renderer>();
                if (rend != null)
                {
                    originalColor = rend.material.color;
                    rend.material.color = highlightColor;
                }

                originalScale = highlightedItem.localScale;
                highlightedItem.localScale = originalScale * highlightScale;

                itemOutline = highlightedItem.GetComponent<Outline>();
                if (itemOutline == null)
                {
                    itemOutline = highlightedItem.gameObject.AddComponent<Outline>();
                    itemOutline.OutlineMode = Outline.Mode.OutlineAll;
                    itemOutline.OutlineColor = highlightColor;
                    itemOutline.OutlineWidth = outlineWidth;
                }
                itemOutline.enabled = true;
            }

            // E 키 입력 시 인벤토리에 추가
            if (Input.GetKeyDown(KeyCode.E))
            {
                ItemObject itemData = holder.itemData;
                if (itemData != null)
                {
                    bool added = inventorySystem.AddItem(new ItemData(itemData.itemName, itemData.icon));
                    if (added)
                    {
                        hit.collider.gameObject.SetActive(false);
                        Debug.Log(itemData.itemName + " 획득!");
                        ClearHighlight();
                    }
                    else
                    {
                        Debug.Log("인벤토리 가득참");
                    }
                }
            }
        }
        else
        {
            ClearHighlight();
        }

        Debug.DrawRay(ray.origin, ray.direction * pickupDistance, Color.red);
    }

    void ClearHighlight()
    {
        if (highlightedItem != null)
        {
            Renderer rend = highlightedItem.GetComponentInChildren<Renderer>();
            if (rend != null) rend.material.color = originalColor;

            highlightedItem.localScale = originalScale;

            if (itemOutline != null) itemOutline.enabled = false;

            highlightedItem = null;
            itemOutline = null;
        }
    }
}
