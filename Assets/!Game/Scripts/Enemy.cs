using UnityEngine;
using UnityEngine.AI;

public class Enemy : MonoBehaviour
{
    [SerializeField] private float _maxHealth = 100f;
    [SerializeField] private float _damage = 10f;

    [SerializeField] private float moveSpeed = 3.5f;
    [SerializeField] private float detectionRange = 15f;
    [SerializeField] private float attackRange = 2f;
    [SerializeField] private float attackCooldown = 1.5f;
    [SerializeField] private float waypointReachDistance = 0.5f;
    [SerializeField] private float losePlayerRange = 25f;

    [SerializeField] private Transform[] waypoints;
    [SerializeField] private Transform eyes;
    [SerializeField] private LayerMask playerLayer;
    [SerializeField] private LayerMask obstacleLayer;
    [SerializeField] private NavMeshAgent _agent;
    [SerializeField] private Transform _targetPlayer;
    [SerializeField] private GunfireController _gunFireController;
    public Health _health;

    private int _currentWaypointIndex = 0;
    private float _lastAttackTime = -999f;
    private Player _targetPlayerScript;

    private enum State { Patrol, Chase, Attack }
    private State _currentState = State.Patrol;


    private void Awake()
    {
        _agent.speed = moveSpeed;
        _agent.stoppingDistance = 0f;
        _agent.autoBraking = true;
    }

    private void Start()
    {
        _health = new Health(0, _maxHealth);

        if (waypoints.Length > 0)
        {
            _agent.destination = waypoints[0].position;
        }
    }


    private void Update()
    {
        if (_health.IsDead)
        {
            _agent.isStopped = true;
            _agent.enabled = false;
            return;
        }

        UpdateState();
        ExecuteState();
    }

    private void UpdateState()
    {
        bool playerDetected = CheckForPlayer();

        switch (_currentState)
        {
            case State.Patrol:
                if (playerDetected)
                    _currentState = State.Chase;
                break;

            case State.Chase:
                if (!playerDetected)
                {
                    _currentState = State.Patrol;
                    ResumePatrol();
                }
                else if (Vector3.Distance(transform.position, _targetPlayer.position) <= attackRange)
                {
                    _currentState = State.Attack;
                }
                break;

            case State.Attack:
                if (!playerDetected || _targetPlayerScript == null || _targetPlayerScript._health.IsDead)
                {
                    _currentState = State.Patrol;
                    ResumePatrol();
                }
                else if (Vector3.Distance(transform.position, _targetPlayer.position) > attackRange)
                {
                    _currentState = State.Chase;
                }
                break;
        }
    }

    private void ExecuteState()
    {
        switch (_currentState)
        {
            case State.Patrol:
                Patrol();
                break;
            case State.Chase:
                Chase();
                break;
            case State.Attack:
                Attack();
                break;
        }
    }
    private void Patrol()
    {
        _agent.stoppingDistance = 0f;
        _agent.isStopped = false;

        if (HasReachedWaypoint())
        {
            GoToNextWaypoint();
        }
    }

    private void Chase()
    {
        _agent.stoppingDistance = 0f;
        _agent.isStopped = false;
        _agent.destination = _targetPlayer.position;

        LookAtTarget(_targetPlayer.position);
    }

    private void Attack()
    {
        _agent.stoppingDistance = attackRange;
        _agent.isStopped = true;

        LookAtTarget(_targetPlayer.position);

        if (Time.time >= _lastAttackTime + attackCooldown)
        {
            if (_targetPlayerScript != null && !_targetPlayerScript._health.IsDead)
            {
                _gunFireController.FireWeapon();
                _targetPlayerScript._health.TakeDamage(_damage, out _);
            }
            _lastAttackTime = Time.time;
        }
    }
    private bool HasReachedWaypoint()
    {
        if (!_agent.hasPath || _agent.pathPending)
            return false;

        float distanceToWaypoint = _agent.remainingDistance;

        bool isAlmostStopped = _agent.velocity.magnitude < 0.1f;

        bool reachedByDistance = distanceToWaypoint <= waypointReachDistance;
        bool reachedBySpeed = isAlmostStopped && distanceToWaypoint < waypointReachDistance * 2f;

        return reachedByDistance || reachedBySpeed;
    }

    private bool CheckForPlayer()
    {
        _targetPlayerScript = _targetPlayer.GetComponent<Player>();

        if (_targetPlayerScript._health.IsDead)
        {
            return false;
        }

        float distToPlayer = Vector3.Distance(eyes.position, _targetPlayer.position);
        if (distToPlayer > detectionRange)
        {
            return false;
        }

        Vector3 dirToPlayer = (_targetPlayer.position - eyes.position).normalized;

        bool hitObstacle = Physics.Raycast(
            eyes.position,
            dirToPlayer,
            out RaycastHit hit,
            distToPlayer,
            obstacleLayer
        );

        Debug.DrawRay(eyes.position, dirToPlayer * distToPlayer, hitObstacle ? Color.red : Color.green, 0.1f);

        if (!hitObstacle)
        {
            return true;
        }

        if (hit.transform == _targetPlayer)
        {
            return true;
        }

        return false;
    }

    private void GoToNextWaypoint()
    {
        _currentWaypointIndex = (_currentWaypointIndex + 1) % waypoints.Length;
        _agent.ResetPath();
        _agent.destination = waypoints[_currentWaypointIndex].position;
    }

    private void ResumePatrol()
    {
        _agent.stoppingDistance = 0f;
        _agent.isStopped = false;

        if (waypoints.Length > 0 && waypoints[_currentWaypointIndex] != null)
        {
            _agent.ResetPath();
            _agent.destination = waypoints[_currentWaypointIndex].position;
        }
    }

    private void LookAtTarget(Vector3 targetPosition)
    {
        Vector3 direction = (targetPosition - transform.position).normalized;
        direction.y = 0f;

        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion lookRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                lookRotation,
                Time.deltaTime * 10f
            );
        }
    }


    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);

        if (waypoints != null && waypoints.Length > 0)
        {
            Gizmos.color = Color.cyan;
            for (int i = 0; i < waypoints.Length; i++)
            {
                if (waypoints[i] != null)
                {
                    Gizmos.DrawSphere(waypoints[i].position, 0.3f);
                    Vector3 next = waypoints[(i + 1) % waypoints.Length].position;
                    Gizmos.DrawLine(waypoints[i].position, next);
                }
            }
        }
    }
}