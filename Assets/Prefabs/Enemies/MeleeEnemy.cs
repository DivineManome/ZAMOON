using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class MeleeEnemy : EnemyController
{
    public List<Transform> waypoints;
    [SerializeField] private PlayerMovement_S _player;

    [SerializeField] private CircleCollider2D attackRange;
    [SerializeField] private Slider enemyHealthSlider;

    private Animator animator;

    private bool _isAttacking = false;

    public float detectRadius = 20f;
    public float loseRadius = 20f;
    public float patrolSpeed = 1.5f;
    public float chaseSpeed = 3.5f;
    public float waitAtWaypoint = 1.5f;
    public float maxRange = 3f; // the acceptable distance the player can be in
    float stopDistance = 1f; // change according to how far you want the enemy to be against the player
    private float attackTimer = 3.0f;
    private float _meleeTimer = 1.0f;

    enum State { Patrol, Chase, Attack }
    State state = State.Patrol;

    NavMeshAgent agent;
    private Rigidbody2D rb;
    List<Vector3> patrolPoints = new List<Vector3>();
    int index;
    float waitTimer;
    //-------------------------------------------------------------------------
    //-------------------------------------------------------------------------
    //-------------------------------------------------------------------------

    private void Awake()
    {
        _itemDrop.type = (Item.Type)Random.Range(0, 2);
        _itemDrop.level = Random.Range(1, 2);

        enemyHealthSlider.minValue = 0;
        enemyHealthSlider.maxValue = _maxHealth;
        enemyHealthSlider.value = _maxHealth;

        agent = GetComponent<NavMeshAgent>();
        agent.obstacleAvoidanceType = ObstacleAvoidanceType.NoObstacleAvoidance;
        agent.updateRotation = false;
        agent.updateUpAxis = false;
        agent.speed = patrolSpeed;
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        name = "Bug #2";

        //if (player == null)
        //{
        //    GameObject ply = GameObject.FindWithTag("Player");
        //    if (ply != null) player = ply.transform;
        //}

        // Save the waypoint positions as coordinates so it doesn't matter that the waypoints are children of this object.
        foreach (Transform wp in waypoints)
        {
            Vector3 point = wp.position;

            // Snap to the nearest valid NavMesh spot
            if (NavMesh.SamplePosition(point, out NavMeshHit hit, 2f, NavMesh.AllAreas))
            {
                point = hit.position;
            }

            patrolPoints.Add(point);
        }

        GoToWaypoint();
    }

    private void Start()
    {
        _player = GameObject.FindWithTag("Player").GetComponent<PlayerMovement_S>();
    }

    //-------------------------------------------------------------------------
    void Update()
    {
        enemyHealthSlider.value = _health;
        if (!agent.isOnNavMesh || died) return;
        base.Update();

        if (_health <= 0) { return; }
        if (state == State.Patrol && player == null)
        {
            Patrol();
        }
        if (player)
        {
            if (player.GetComponentInParent<PlayerMovement_S>())
            {
                _player = player.gameObject.GetComponentInParent<PlayerMovement_S>();
            }
            MainController mc = player.GetComponentInParent<MainController>();
            if (mc && mc.CurrentHealth <= 0)
            {
                player = null;
                return;
            }
            _targetAttacking = player.gameObject;
            float dist = Vector2.Distance(transform.position, player.position);
            Vector3 dir = (transform.position - player.position).normalized;
            Vector3 targetPos = player.position + dir * stopDistance;
            if (state == State.Patrol)
            {
                if (dist <= detectRadius)
                {
                    state = State.Chase;
                    agent.speed = chaseSpeed;
                    AttackPlayer();
                }
                else
                {
                    Patrol();
                    if (_player && _player.enemies.Contains(this))
                    {
                        _player.enemies.Remove(this);
                        _player = null;
                    }
                }
            }
            else if (state == State.Chase) // CHASE PART
            {
                if (dist > loseRadius)
                {
                    state = State.Patrol;
                    agent.speed = patrolSpeed;
                    GoToWaypoint();
                    if (_player && _player.enemies.Contains(this))
                    {
                        _player.enemies.Remove(this);
                        _player = null;
                    }
                }
                else
                {
                    agent.SetDestination(targetPos);
                    state = State.Attack;
                }
            }
            else if (state == State.Attack)
            {
                AttackPlayer();
                attackTimer = 3.0f;
                if (dist > maxRange)
                {
                    state = State.Chase;
                }
            }
        }
        else
        {
            Patrol();
        }
    }

    //-------------------------------------------------------------------------
    void Patrol()
    {
        if (patrolPoints.Count == 0) return;

        if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance)
        {
            waitTimer -= Time.deltaTime;

            if (waitTimer <= 0f)
            {
                index = (index + 1) % patrolPoints.Count;
                GoToWaypoint();
            }
        }
    }
    //-------------------------------------------------------------------------
    void GoToWaypoint()
    {
        if (patrolPoints.Count == 0) return;

        agent.SetDestination(patrolPoints[index]);

        waitTimer = waitAtWaypoint;
    }

    //-------------------------------------------------------------------------

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectRadius);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, loseRadius);
    }

    void AttackPlayer()
    {
        if (_meleeTimer <= 0)
        {
            if (_isAttacking)
            {
                attackRange.enabled = false;
                _meleeTimer = 1.0f;
                animator.SetBool("IsAttacking", false);
                animator.SetBool("LookRight", false);
                animator.SetBool("LookLeft", false);
                animator.SetBool("LookFront", false);
                _isAttacking = false;
            }
            else
            {
                attackRange.enabled = true;
                _meleeTimer = 1.3f;
                animator.SetBool("IsAttacking", true);
                Vector2 dir = player.position - transform.position;
                if (dir.x > 0.5)
                {
                    animator.SetBool("LookRight", true);
                }
                if (dir.x < -0.5)
                {
                    animator.SetBool("LookLeft", true);
                }
                else
                {
                    animator.SetBool("LookFront", true);
                }
                _isAttacking = true;
            }
        }
        else
        {
            _meleeTimer -= Time.deltaTime;
        }
    }

    IEnumerator Wait(float time, GameObject gameObject)
    {
        yield return new WaitForSeconds(time);
        died = true;
        yield return new WaitForSeconds(Time.deltaTime);
        Destroy(gameObject);
    }

    protected override void Died()
    {
        if (!hasGotDrop)
        {
            hasGotDrop = true;
            if (_player)
            {
                _itemDrop.type = (Item.Type)Random.Range(0, 2);
                _itemDrop.level = Random.Range(1, 1);
                _player.AddToInventory(_itemDrop);
            }
            StartCoroutine(Wait(3f, gameObject));
        }
    }
}
