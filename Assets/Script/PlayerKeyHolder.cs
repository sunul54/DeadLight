using UnityEngine;

public class PlayerKeyHolder : MonoBehaviour
{
    [Header("Key Object")]
    public GameObject keyObject; // 손에 들린 열쇠 모델

    public bool HasKey()
    {
        return keyObject != null && keyObject.activeSelf;
    }

    public void HoldKey()
    {
        if (keyObject != null)
        {
            keyObject.SetActive(true);
            Debug.Log("열쇠 들고 있음 상태 ON");
        }
        else
        {
            Debug.Log("keyObject가 연결 안 됨");
        }
    }

    public void RemoveKey()
    {
        if (keyObject != null)
            keyObject.SetActive(false);
    }
}