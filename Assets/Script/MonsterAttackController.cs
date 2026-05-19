using UnityEngine;

public class MonsterAttackController : MonoBehaviour
{
    private MonsterDamageHitbox[] hitboxes;
    private int attackId = 0;

    void Awake()
    {
        // 자식 오브젝트 전부 자동 수집
        hitboxes = GetComponentsInChildren<MonsterDamageHitbox>();
    }

    // 애니메이션 이벤트 (공격 시작)
    public void EnableAttackDamage()
    {
        attackId++;

        foreach (var h in hitboxes)
            h.EnableDamage(attackId);
    }

    // 애니메이션 이벤트 (공격 종료)
    public void DisableAttackDamage()
    {
        foreach (var h in hitboxes)
            h.DisableDamage();
    }
}
