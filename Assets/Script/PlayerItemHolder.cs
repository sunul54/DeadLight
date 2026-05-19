using UnityEngine;

public class PlayerItemHolder : MonoBehaviour
{
    [Header("씬에 배치된 아이템 오브젝트")]
    [SerializeField] private GameObject[] sceneItems;

    private GameObject currentItem;

    // 아이템 토글 (보이기/숨기기)
    public void ToggleItem(string itemName)
    {
        // 클릭한 아이템이 이미 활성화되어 있다면 비활성화
        if (currentItem != null && currentItem.name == itemName)
        {
            currentItem.SetActive(false);
            currentItem = null;
            return;
        }

        // 기존 활성 아이템 숨기기
        if (currentItem != null)
            currentItem.SetActive(false);

        // 이름으로 씬 오브젝트 찾기
        foreach (GameObject obj in sceneItems)
        {
            if (obj.name == itemName)
            {
                currentItem = obj;
                currentItem.SetActive(true);
                return;
            }
        }

        Debug.LogWarning($"'{itemName}' 오브젝트를 sceneItems에서 찾을 수 없습니다.");
    }
}
