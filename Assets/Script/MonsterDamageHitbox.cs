using UnityEngine;

public class MonsterDamageHitbox : MonoBehaviour
{
    private bool canDamage = false;
    private int currentAttackId = -1;
    private int lastHitAttackId = -1;

    public void EnableDamage(int attackId)
    {
        canDamage = true;
        currentAttackId = attackId;
    }

    public void DisableDamage()
    {
        canDamage = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!canDamage) return;
        if (currentAttackId == lastHitAttackId) return;

        if (other.CompareTag("Player"))
        {
            PlayerStatus player = other.GetComponent<PlayerStatus>();
            if (player != null)
            {
                player.TakeDamage();
                lastHitAttackId = currentAttackId;
            }
        }
    }
}
