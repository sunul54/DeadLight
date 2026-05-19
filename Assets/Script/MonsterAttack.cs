using UnityEngine;
using UnityEngine.AI;

public class MonsterAttack : MonoBehaviour
{
    [Header("공격 상태")]
    public bool isAttacking = false;
    private bool hasDealtDamage = false;

    [Header("플레이어 설정")]
    public Transform player;
    public float detectDistance = 3f;

    [Header("공격 쿨타임")]
    public float attackCooldown = 1.2f;
    public bool canAttack = true;

    [Header("애니메이션")]
    public Animator animator;
    public string attackTriggerName = "Attack";

    [Header("사운드")]
    public AudioClip attackSound;
    private AudioSource audioSource;

    [Header("이동")]
    public NavMeshAgent agent;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        if (agent == null)
            agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        if (player == null) return;

        float distance = Vector3.Distance(transform.position, player.position);

        // 공격 중일 때만 데미지 판정
        if (isAttacking && !hasDealtDamage && distance <= detectDistance)
        {
            DealDamage();
        }
    }

    public void TryAttack(Transform targetPlayer)
    {
        if (!canAttack || targetPlayer == null) return;

        player = targetPlayer;
        float distance = Vector3.Distance(transform.position, player.position);

        if (distance <= detectDistance)
        {
            StartAttack();
        }
    }

    void StartAttack()
    {
        canAttack = false;
        hasDealtDamage = false;

        if (agent != null)
        {
            agent.isStopped = true;
            agent.velocity = Vector3.zero;
            agent.ResetPath();
        }

        if (animator != null)
            animator.SetTrigger(attackTriggerName);

        Invoke(nameof(ResetAttack), attackCooldown);
    }

    void DealDamage()
    {
        hasDealtDamage = true;

        if (player != null)
        {
            PlayerStatus hp = player.GetComponent<PlayerStatus>();
            if (hp != null)
                hp.TakeDamage();
        }

        if (attackSound != null)
            audioSource.PlayOneShot(attackSound);
    }

    void ResetAttack()
    {
        canAttack = true;
    }

    // 애니메이션 이벤트
    public void inAttack() => isAttacking = true;
    public void outAttack()
    {
        isAttacking = false;
        if (agent != null)
            agent.isStopped = false;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectDistance);
    }
}
