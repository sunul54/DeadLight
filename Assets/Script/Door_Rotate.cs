using UnityEngine;
using System.Collections;

public class Door_Rotate : MonoBehaviour
{
    [Header("Door Settings")]
    public float openAngle = 90f;
    public float openSpeed = 2f;

    [Header("Lock Settings")]
    public bool isLocked = false;

    private bool isOpen = false;
    private Quaternion closedRotation;
    private Quaternion openRotation;

    void Start()
    {
        closedRotation = transform.rotation;
        openRotation = Quaternion.Euler(transform.eulerAngles + Vector3.up * openAngle);
    }
    
    public void TryToggleDoor()
    {
        Debug.Log("TryToggleDoor 호출됨 / isLocked = " + isLocked);

        if (isLocked)
        {
            if (PlayerHoldingKey())
            {
                Debug.Log("열쇠 있음 → 열림");
                isLocked = false;
                ToggleDoor();
            }
            else
            {
                Debug.Log("열쇠 없음 → 열리지 않음");
            }
            return;
        }

        ToggleDoor();
    }

    public void ToggleDoor()
    {
        isOpen = !isOpen;
        StopAllCoroutines();
        StartCoroutine(RotateDoor());
    }

    IEnumerator RotateDoor()
    {
        Quaternion target = isOpen ? openRotation : closedRotation;

        while (Quaternion.Angle(transform.rotation, target) > 0.1f)
        {
            transform.rotation = Quaternion.Lerp(
                transform.rotation,
                target,
                Time.deltaTime * openSpeed
            );
            yield return null;
        }

        transform.rotation = target;
    }

    bool PlayerHoldingKey()
    {
        PlayerKeyHolder holder = FindObjectOfType<PlayerKeyHolder>();
        if (holder == null) return false;

        return holder.HasKey();
    }
}