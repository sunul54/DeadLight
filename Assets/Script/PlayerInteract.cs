using UnityEngine;
using TMPro;

public class PlayerInteract : MonoBehaviour
{
    [Header("Player Settings")]
    public Camera playerCamera;
    public float interactDistance = 3f;

    [Header("Inventory System")]
    public InventorySystem inventorySystem;

    [Header("UI")]
    public TextMeshProUGUI interactionTextUI;

    [Header("Item Highlight")]
    public Color itemHighlightColor = Color.yellow;
    public float itemHighlightScale = 1.2f;
    public float outlineWidth = 5f;

    private Transform highlightedItem;
    private Color originalItemColor;
    private Vector3 originalItemScale;
    private Outline itemOutline;

    private Door_Rotate currentDoor;
    private Outline highlightedDoorOutline;

    void Update()
    {
        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        RaycastHit hit;
        bool detected = Physics.Raycast(ray, out hit, interactDistance);

        // ================= 아이템 =================
        if (detected && hit.collider.CompareTag("Item"))
        {
            interactionTextUI.text = "E 키로 아이템 획득";
            interactionTextUI.enabled = true;

            HighlightItem(hit.collider.transform);

            if (Input.GetKeyDown(KeyCode.E))
            {
                ItemHolder holder = hit.collider.GetComponent<ItemHolder>();
                if (holder != null && holder.itemData != null)
                {
                    bool added = inventorySystem.AddItem(
                        new ItemData(holder.itemData.itemName, holder.itemData.icon)
                    );

                    if (added)
                    {
                        hit.collider.gameObject.SetActive(false);
                        ClearItemHighlight();
                    }
                }
            }

            ClearDoorHighlight();
        }

        // ================= 제작대 (엔진 제작) =================
        else if (detected && hit.collider.CompareTag("CraftingTable"))
        {
            CraftingTable table = hit.collider.GetComponent<CraftingTable>();

            if (table != null)
            {
                if (table.crafted)
                {
                    interactionTextUI.text = "이미 제작함";
                }
                else if (table.CanCraft(inventorySystem))
                {
                    interactionTextUI.text = "F 키로 엔진 제작";

                    if (Input.GetKeyDown(KeyCode.F))
                    {
                        table.Craft(inventorySystem);
                    }
                }
                else
                {
                    interactionTextUI.text = "재료 부족";
                }

                interactionTextUI.enabled = true;
            }

            ClearItemHighlight();
            ClearDoorHighlight();
        }

        // ================= 문 =================
        else if (detected && hit.collider.CompareTag("Door"))
        {
            Door_Rotate door = hit.collider.GetComponent<Door_Rotate>();
            if (door != null)
            {
                currentDoor = door;
                HighlightDoor(hit.collider.gameObject);

                if (door.isLocked)
                {
                    // 플레이어가 열쇠를 가지고 있는지 확인
                    PlayerKeyHolder holder = FindObjectOfType<PlayerKeyHolder>();
                    if (holder != null && holder.HasKey())
                    {
                        interactionTextUI.text = "F 키로 문 열기 (열쇠 있음)";
                    }
                    else
                    {
                        interactionTextUI.text = "열쇠 필요";
                    }
                }
                else
                {
                    interactionTextUI.text = "F 키로 문 열기";
                }

                interactionTextUI.enabled = true;

                if (Input.GetKeyDown(KeyCode.F) && currentDoor != null)
                {
                    currentDoor.TryToggleDoor();
                }

                ClearItemHighlight();
            }
        }

        // ================= 보트 (수리 + 엔딩) =================
        else if (detected && hit.collider.CompareTag("Boat"))
        {
            BoatRepair repair = hit.collider.GetComponent<BoatRepair>();
            BoatEnding ending = hit.collider.GetComponent<BoatEnding>();

            if (repair != null && !repair.repaired)
            {
                if (repair.CanRepair(inventorySystem))
                {
                    interactionTextUI.text = "F 키로 보트 수리";

                    if (Input.GetKeyDown(KeyCode.F))
                    {
                        repair.Repair(inventorySystem);
                    }
                }
                else
                {
                    interactionTextUI.text = "보트 수리에 필요한 부품이 부족하다";
                }

                interactionTextUI.enabled = true;
            }
            else if (ending != null && ending.CanEscape())
            {
                interactionTextUI.text = "F 키로 보트 탑승 (탈출)";
                interactionTextUI.enabled = true;

                if (Input.GetKeyDown(KeyCode.F))
                {
                    ending.PlayEnding();
                }
            }
            else
            {
                interactionTextUI.text = "이미 수리된 보트다";
                interactionTextUI.enabled = true;
            }

            ClearItemHighlight();
            ClearDoorHighlight();
        }

        // ================= 아무것도 아님 =================
        else
        {
            interactionTextUI.enabled = false;
            ClearItemHighlight();
            ClearDoorHighlight();
            currentDoor = null;
        }

        Debug.DrawRay(ray.origin, ray.direction * interactDistance, Color.red);
    }

    // ================= 아이템 하이라이트 =================
    void HighlightItem(Transform item)
    {
        if (highlightedItem == item) return;

        ClearItemHighlight();
        highlightedItem = item;

        Renderer rend = highlightedItem.GetComponentInChildren<Renderer>();
        if (rend != null)
        {
            originalItemColor = rend.material.color;
            rend.material.color = itemHighlightColor;
        }

        originalItemScale = highlightedItem.localScale;
        highlightedItem.localScale = originalItemScale * itemHighlightScale;

        itemOutline = highlightedItem.GetComponent<Outline>();
        if (itemOutline == null)
            itemOutline = highlightedItem.gameObject.AddComponent<Outline>();

        itemOutline.OutlineMode = Outline.Mode.OutlineAll;
        itemOutline.OutlineColor = itemHighlightColor;
        itemOutline.OutlineWidth = outlineWidth;
        itemOutline.enabled = true;
    }

    void ClearItemHighlight()
    {
        if (highlightedItem == null) return;

        Renderer rend = highlightedItem.GetComponentInChildren<Renderer>();
        if (rend != null)
            rend.material.color = originalItemColor;

        highlightedItem.localScale = originalItemScale;

        if (itemOutline != null)
            itemOutline.enabled = false;

        highlightedItem = null;
        itemOutline = null;
    }

    // ================= 문 하이라이트 =================
    void HighlightDoor(GameObject doorObj)
    {
        if (highlightedDoorOutline != null &&
            highlightedDoorOutline.gameObject == doorObj) return;

        ClearDoorHighlight();

        Outline outline = doorObj.GetComponent<Outline>();
        if (outline == null)
            outline = doorObj.AddComponent<Outline>();

        outline.OutlineMode = Outline.Mode.OutlineAll;
        outline.OutlineColor = Color.white;
        outline.OutlineWidth = 6f;

        highlightedDoorOutline = outline;
    }

    void ClearDoorHighlight()
    {
        if (highlightedDoorOutline != null)
        {
            Destroy(highlightedDoorOutline);
            highlightedDoorOutline = null;
        }
    }
}
