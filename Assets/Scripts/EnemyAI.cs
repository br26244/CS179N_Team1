using UnityEngine;
using UnityEngine.AI;

public enum EnemyState { Idle, Patrol, Chase, Lost, Attack, Cooldown, Reposition }

public class EnemyAI : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] protected EnemyData data;

    [Header("Zones")]
    [SerializeField] private Collider patrolZone;
    [SerializeField] private Collider chaseZone;

    [Header("Scene")]
    [SerializeField] private Transform player;

    [Header("Debug")]
    [SerializeField] private bool debugMode = false;

    protected NavMeshAgent agent;
    protected Animator     animator;
    protected EnemyHealth  health;

    protected EnemyState state = EnemyState.Idle;

    // True on spawn; set false when an attack attempt ends; set true when reposition completes.
    // Guards entry into Attack/Cooldown — enemy must reposition between attack sequences.
    protected bool hasRepositioned = true;

    private float   idleTimer;
    private float   lostTimer;
    private float   attackTimer;
    private float   cooldownTimer;
    private Vector3 lastKnownPosition;
    private Vector3 repositionTarget;

    protected virtual void Start()
    {
        agent    = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();
        health   = GetComponent<EnemyHealth>();

        if (data == null)
        {
            Debug.LogError($"[{gameObject.name}] EnemyAI has no EnemyData assigned.", this);
            enabled = false;
            return;
        }

        agent.speed        = data.moveSpeed;
        agent.angularSpeed = data.angularSpeed;
        agent.acceleration = 999f;
        agent.autoBraking  = false;
        agent.areaMask     = NavMesh.AllAreas;
        agent.radius       = data.obstacleAvoidanceRadius;

        if (player == null)
        {
            GameObject p = GameObject.FindWithTag("Player");
            if (p != null) player = p.transform;
        }

        EnterIdle();
    }

    protected virtual void Update()
    {
        if (IsDead()) return;

        switch (state)
        {
            case EnemyState.Idle:   UpdateIdle();   break;
            case EnemyState.Patrol: UpdatePatrol(); break;
            case EnemyState.Chase:  UpdateChase();  break;
            case EnemyState.Lost:   UpdateLost();   break;
            case EnemyState.Attack:      UpdateAttack();      break;
            case EnemyState.Cooldown:    UpdateCooldown();    break;
            case EnemyState.Reposition:  UpdateReposition();  break;
        }

        UpdateAnimator();
    }

    // ── States ────────────────────────────────────────────────────────────

    private void Log(string msg)
    {
        if (debugMode) Debug.Log($"[{gameObject.name}] {msg}");
    }

    private void EnterIdle()
    {
        Log("→ Idle");
        state = EnemyState.Idle;
        agent.ResetPath();
        idleTimer = Random.Range(data.minIdleTime, data.maxIdleTime);
    }

    private void UpdateIdle()
    {
        if (CanSeePlayer()) { EnterChase(); return; }
        idleTimer -= Time.deltaTime;
        if (idleTimer <= 0f) EnterPatrol();
    }

    private void EnterPatrol()
    {
        Vector3 destination;
        if (TryGetPatrolPoint(out destination))
        {
            Log($"→ Patrol  dest={destination}");
            state = EnemyState.Patrol;
            agent.SetDestination(destination);
        }
        else
        {
            Log("→ Patrol failed to find point, falling back to Idle");
            EnterIdle();
        }
    }

    private void UpdatePatrol()
    {
        if (CanSeePlayer()) { EnterChase(); return; }
        if (!agent.pathPending && agent.remainingDistance <= data.arrivedThreshold)
            EnterIdle();
    }

    private void EnterChase()
    {
        Log("→ Chase");
        state             = EnemyState.Chase;
        lastKnownPosition = player.position;
        agent.SetDestination(lastKnownPosition);
    }

    private void UpdateChase()
    {
        if (!IsPlayerInChaseZone()) { EnterPatrol(); return; }

        if (CanSeePlayer())
        {
            lastKnownPosition = player.position;
            agent.SetDestination(lastKnownPosition);

            if (IsPlayerInAttackRange())
            {
                if (!hasRepositioned)   { EnterReposition(); return; }
                if (cooldownTimer > 0f) EnterCooldown();
                else                   EnterAttack();
                return;
            }
        }
        else
        {
            EnterLost();
        }
    }

    private void EnterAttack()
    {
        float roll = Random.value;
        if (roll < data.attackChance)
        {
            Debug.Log($"[{gameObject.name}] Attack roll PASSED: {roll:F2} < {data.attackChance:F2}");
            Log("→ Attack");
            state       = EnemyState.Attack;
            attackTimer = Random.Range(data.minAttackTime, data.maxAttackTime);
            Debug.Log($"[{gameObject.name}] Attack duration rolled: {attackTimer:F2}s");
            agent.ResetPath();
            agent.updateRotation = false;
        }
        else
        {
            Debug.Log($"[{gameObject.name}] Attack roll FAILED: {roll:F2} >= {data.attackChance:F2}");
            hasRepositioned = false;
            EnterReposition();
        }
    }

    private void UpdateAttack()
    {
        // Leaving the chase zone fully abandons the attack.
        if (!IsPlayerInChaseZone()) { agent.updateRotation = true; EnterPatrol(); return; }

        // Countdown always runs to completion even if the player has left attack range.
        attackTimer -= Time.deltaTime;
        Log($"Attacking... time left: {attackTimer:F2}s");
        if (attackTimer <= 0f)
        {
            agent.updateRotation = true;
            cooldownTimer        = data.attackCooldown;
            hasRepositioned      = false;
            EnterReposition();
            return;
        }

        // Keep facing the player for the full duration.
        FacePlayer(data.aimSpeed);
    }

    private void EnterCooldown()
    {
        Debug.Log($"→ Cooldown  remaining={cooldownTimer:F2}s");
        // Only reset the timer on a fresh cooldown entry; resume uses the leftover value.
        if (cooldownTimer <= 0f)
            cooldownTimer = data.attackCooldown;
        state = EnemyState.Cooldown;
        agent.ResetPath();
        agent.updateRotation = false;
    }

    private void UpdateCooldown()
    {
        // Leaving the chase zone cancels the cooldown entirely.
        if (!IsPlayerInChaseZone())
        {
            cooldownTimer        = 0f;
            agent.updateRotation = true;
            EnterPatrol();
            return;
        }

        // Player left attack range — pause cooldown and chase.
        if (!IsPlayerInAttackRange())
        {
            agent.updateRotation = true;
            EnterChase();
            return;
        }

        cooldownTimer -= Time.deltaTime;
        Log($"Cooldown... time left: {cooldownTimer:F2}s");
        if (cooldownTimer <= 0f)
        {
            cooldownTimer   = 0f;
            hasRepositioned = false;
            agent.updateRotation = true;
            EnterReposition();
            return;
        }

        FacePlayer(data.aimSpeed);
    }

    private void FacePlayer(float degreesPerSecond)
    {
        if (player == null) return;
        Vector3 dir = player.position - transform.position;
        dir.y = 0f;
        if (dir.sqrMagnitude <= 0.001f) return;
        Quaternion target = Quaternion.LookRotation(dir);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, target, degreesPerSecond * Time.deltaTime);
    }

    private void EnterReposition()
    {
        Log("→ Reposition");
        agent.updateRotation = true;

        Vector3 destination;
        if (TryGetRepositionPoint(out destination))
        {
            state             = EnemyState.Reposition;
            repositionTarget  = destination;
            agent.SetDestination(destination);
        }
        else
        {
            Log("→ Reposition failed to find point, skipping");
            hasRepositioned = true;
            EnterChase();
        }
    }

    private void UpdateReposition()
    {
        // Always track player so lost state cannot interrupt us.
        if (player != null)
            lastKnownPosition = player.position;

        if (!agent.pathPending && agent.remainingDistance <= data.arrivedThreshold)
        {
            hasRepositioned = true;
            if (IsPlayerInAttackRange())
            {
                if (cooldownTimer > 0f) EnterCooldown();
                else                   EnterAttack();
            }
            else
            {
                EnterChase();
            }
        }
    }

    private bool TryGetRepositionPoint(out Vector3 result)
    {
        if (player == null) { result = transform.position; return false; }

        for (int i = 0; i < 20; i++)
        {
            Vector3 candidate = transform.position + Random.insideUnitSphere * data.patrolRadius;
            candidate.y = transform.position.y;

            NavMeshHit hit;
            if (NavMesh.SamplePosition(candidate, out hit, data.patrolRadius, NavMesh.AllAreas))
            {
                if (Vector3.Distance(hit.position, player.position) <= data.TotalRange)
                {
                    result = hit.position;
                    return true;
                }
            }
        }

        result = transform.position;
        return false;
    }

    private void EnterLost()
    {
        Log($"→ Lost  lastKnown={lastKnownPosition}");
        state     = EnemyState.Lost;
        lostTimer = 0f;
        agent.SetDestination(lastKnownPosition);
    }

    private void UpdateLost()
    {
        if (!IsPlayerInChaseZone()) { EnterPatrol(); return; }
        if (CanSeePlayer()) { EnterChase(); return; }
        lostTimer += Time.deltaTime;
        if (lostTimer >= data.lostDuration) EnterPatrol();
    }

    // ── Helpers ───────────────────────────────────────────────────────────

    private bool IsInsideCollider(Collider col, Vector3 point)
    {
        return Vector3.Distance(col.ClosestPoint(point), point) < 0.01f;
    }

    private bool IsPlayerInChaseZone()
    {
        if (player == null) return false;
        if (chaseZone == null) return true;
        return IsInsideCollider(chaseZone, player.position);
    }

    private bool IsPlayerInAttackRange()
    {
        if (player == null) return false;
        return Vector3.Distance(transform.position, player.position) <= data.TotalRange;
    }

    private bool CanSeePlayer()
    {
        if (player == null)
        {
            Log("CanSeePlayer: player is null");
            return false;
        }

        if (chaseZone != null && !IsInsideCollider(chaseZone, player.position))
        {
            Log($"CanSeePlayer: player outside chaseZone  playerPos={player.position}");
            return false;
        }

        Vector3 toPlayer = player.position - transform.position;
        if (toPlayer.magnitude > data.detectionRange)
        {
            Log($"CanSeePlayer: out of range  dist={toPlayer.magnitude:F2}  max={data.detectionRange}");
            return false;
        }

        Vector3 eyePosition = transform.position + Vector3.up * 1.5f;
        // Exclude this enemy's own layer so enemies don't block each other's sight.
        int layerMask = data.sightBlockMask & ~(1 << gameObject.layer);
        if (Physics.Raycast(eyePosition, toPlayer.normalized, out RaycastHit hit, toPlayer.magnitude, layerMask))
        {
            Log($"CanSeePlayer: sight blocked by '{hit.collider.gameObject.name}'");
            return false;
        }

        return true;
    }

    private bool TryGetPatrolPoint(out Vector3 result)
    {
        Vector3 origin = patrolZone != null ? patrolZone.bounds.center : transform.position;

        for (int i = 0; i < 10; i++)
        {
            Vector3 candidate = origin + Random.insideUnitSphere * data.patrolRadius;
            candidate.y = origin.y;

            NavMeshHit hit;
            if (NavMesh.SamplePosition(candidate, out hit, data.patrolRadius, NavMesh.AllAreas))
            {
                if (patrolZone == null || IsInsideCollider(patrolZone, hit.position))
                {
                    result = hit.position;
                    return true;
                }
            }
        }

        result = transform.position;
        return false;
    }

    public void SetPatrolZone(Collider zone) => patrolZone = zone;
    public void SetChaseZone(Collider zone)  => chaseZone  = zone;

    private void UpdateAnimator()
    {
        if (animator == null) return;
        animator.SetFloat("Speed", agent.velocity.magnitude);
        animator.SetBool("IsAttacking", state == EnemyState.Attack);
    }

    protected bool IsDead() => health != null && health.health <= 0f;
}
