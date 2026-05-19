using UnityEngine;
using TMPro;

public class DoorRayInteract : MonoBehaviour
{
    [Header("플레이어 설정")]
    public Camera playerCamera;
    public float interactDistance = 3f;

    [Header("UI")]
    public TextMeshProUGUI interactionTextUI;

    private Door_Rotate currentDoor;
    private Outline highlightedOutline; // 현재 강조 중인 문

    void Update()
    {
        CheckDoorInView();
        HandleInteraction();
    }

    void CheckDoorInView()
    {
        Ray ray = new Ray(playerCamera.transform.position, playerCamera.transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, interactDistance))
        {
            if (hit.collider.CompareTag("Door"))
            {
                Door_Rotate door = hit.collider.GetComponent<Door_Rotate>();
                if (door != null)
                {
                    if (interactionTextUI != null)
                    {
                        interactionTextUI.text = "F키로 문 열기";
                        interactionTextUI.enabled = true;
                    }

                    // 문 강조 (하이라이트)
                    HighlightDoor(hit.collider.gameObject);
                    currentDoor = door;
                    return;
                }
            }
        }

        currentDoor = null;
        if (interactionTextUI != null)
            interactionTextUI.enabled = false;

        // 문 감지가 안될 때 강조 해제
        RemoveHighlight();
    }

    void HandleInteraction()
    {
        if (currentDoor != null && Input.GetKeyDown(KeyCode.F))
        {
            currentDoor.TryToggleDoor();
        }
    }

    void HighlightDoor(GameObject doorObj)
    {
        // 이미 같은 문이라면 다시 처리 안 함
        if (highlightedOutline != null && highlightedOutline.gameObject == doorObj) return;

        RemoveHighlight();

        // Outline 컴포넌트 추가 (없다면)
        Outline outline = doorObj.GetComponent<Outline>();
        if (outline == null)
            outline = doorObj.AddComponent<Outline>();

        outline.OutlineMode = Outline.Mode.OutlineAll;
        outline.OutlineColor = Color.white;
        outline.OutlineWidth = 6f;

        highlightedOutline = outline;
    }

    void RemoveHighlight()
    {
        if (highlightedOutline != null)
        {
            Destroy(highlightedOutline);
            highlightedOutline = null;
        }
    }
}
