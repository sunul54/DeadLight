using UnityEngine;
using UnityEngine.AI;

public class MonsterAI : MonoBehaviour
{
    [Header("활성화 조건")]
    public bool activateImmediately = false;

    [Header("퀘스트 연동")]
    public QuestSystem questSystem;
    public int requiredQuestIndex = 0;
    public float activateDelay = 2f;

    [Header("플레이어 설정")]
    public Transform player;

    [Header("공격 연동")]
    public MonsterAttack monsterAttack;

    [Header("추격 설정")]
    public float chaseRange = 10f;
    public float stopRange = 2.2f;
    public float minDistanceToPlayer = 1.5f;

    [Header("순찰 설정")]
    public float patrolRadius = 5f;
    public float idleDuration = 2f;

    [Header("이동 속도 설정")]
    public float moveSpeed = 3f;
    public float acceleration = 8f;
    public float angularSpeed = 120f;
    public float retreatSpeed = 2f;

    [Header("애니메이션 설정")]
    public float speedThreshold = 0.05f;
    public float walkSmoothTime = 0.1f;

    private NavMeshAgent agent;
    private Animator animator;

    private Vector3 startPosition;
    private Vector3 patrolTarget;

    private bool isIdle = false;
    private float idleTimer = 0f;

    private bool isActivated = false;
    private float activateTimer = 0f;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
        animator.applyRootMotion = false;

        agent.speed = moveSpeed;
        agent.acceleration = acceleration;
        agent.angularSpeed = angularSpeed;

        startPosition = transform.position;

        if (monsterAttack != null)
            monsterAttack.canAttack = false;

        // ⭐ 활성화 방식 선택
        if (activateImmediately)
        {
            ActivateMonster();
        }
        else
        {
            agent.isStopped = true;
            animator.SetBool("isSleep", true);
        }
    }

    void Update()
    {
        if (!isActivated)
        {
            if (!activateImmediately)
                HandleActivation();
            return;
        }

        if (player == null) return;

        float distanceToPlayer = Vector3.Distance(transform.position, player.position);

        HandleMovement(distanceToPlayer);
        HandleAttack(distanceToPlayer);
        HandleAnimation();
    }

    void HandleActivation()
    {
        animator.SetBool("isSleep", true);

        if (monsterAttack != null)
            monsterAttack.canAttack = false;

        if (questSystem != null && questSystem.IsQuestCleared(requiredQuestIndex))
        {
            activateTimer += Time.deltaTime;

            if (activateTimer >= activateDelay)
            {
                ActivateMonster();
            }
        }
    }

    void ActivateMonster()
    {
        isActivated = true;
        agent.isStopped = false;
        SetNewPatrolTarget();

        if (monsterAttack != null)
            monsterAttack.canAttack = true;

        animator.SetBool("isSleep", false);
    }

    // ---------------- 이하 기존 로직 그대로 ----------------

    void HandleMovement(float distanceToPlayer)
    {
        if (distanceToPlayer <= minDistanceToPlayer)
        {
            Vector3 retreatDir = (transform.position - player.position).normalized;
            agent.isStopped = false;
            agent.SetDestination(transform.position + retreatDir * retreatSpeed);
        }
        else if (distanceToPlayer <= chaseRange && distanceToPlayer > stopRange)
        {
            agent.isStopped = false;
            agent.SetDestination(player.position);
        }
        else if (distanceToPlayer > chaseRange)
        {
            PatrolWithIdle();
        }
        else
        {
            agent.isStopped = true;
        }
    }

    void HandleAttack(float distanceToPlayer)
    {
        if (monsterAttack == null) return;

        if (distanceToPlayer <= stopRange)
        {
            monsterAttack.TryAttack(player);
        }
    }

    void HandleAnimation()
    {
        float horizontalSpeed = new Vector3(agent.velocity.x, 0, agent.velocity.z).magnitude;
        bool movingNow = horizontalSpeed > speedThreshold;

        animator.SetBool("isWalking", movingNow);
        animator.speed = movingNow
            ? Mathf.Clamp(horizontalSpeed / moveSpeed, 0.5f, 1.5f)
            : 1f;
    }

    void PatrolWithIdle()
    {
        if (isIdle)
        {
            idleTimer += Time.deltaTime;
            agent.isStopped = true;

            if (idleTimer >= idleDuration)
            {
                isIdle = false;
                SetNewPatrolTarget();
            }
            return;
        }

        if (!agent.pathPending && agent.remainingDistance < 0.5f)
        {
            isIdle = true;
            idleTimer = 0f;
        }
        else if (!agent.hasPath)
        {
            SetNewPatrolTarget();
        }
    }

    void SetNewPatrolTarget()
    {
        Vector3 randomPoint = startPosition + Random.insideUnitSphere * patrolRadius;

        if (NavMesh.SamplePosition(randomPoint, out NavMeshHit hit, patrolRadius, NavMesh.AllAreas))
        {
            patrolTarget = hit.position;
            agent.isStopped = false;
            agent.SetDestination(patrolTarget);
        }
    }
}
