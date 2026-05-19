using UnityEngine;

[CreateAssetMenu(fileName = "New Item", menuName = "Inventory/Item")]
public class ItemObject : ScriptableObject
{
    [Header("Item Info")]
    public string itemName;      // 아이템 이름
    public Sprite icon;          // 아이콘 이미지
    // handObject는 제거 → 씬 오브젝트는 MonoBehaviour에서 관리
}
