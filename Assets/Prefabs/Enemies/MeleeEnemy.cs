using DG.Tweening;
using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.AI;

public class MeleeEnemy : EnemyController
{
    public List<Transform> waypoints;
    [SerializeField] private PlayerMovement_S _player;

    [SerializeField] private CircleCollider2D attackRange;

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
        _itemDrop.level = Random.Range(1, 5);

        agent = GetComponent<NavMeshAgent>();
        agent.obstacleAvoidanceType = ObstacleAvoidanceType.NoObstacleAvoidance;
        agent.updateRotation = false;
        agent.updateUpAxis = false;
        agent.speed = patrolSpeed;
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        name = "Bug #1";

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

    //-------------------------------------------------------------------------
    void Update()
    {
        if (!agent.isOnNavMesh || died) return;
        base.Update();

        if (_health <= 0) { return; }

        Vector2 velocity = agent.velocity;
        float speed = velocity.sqrMagnitude;

        if (speed > 0)
        {
            animator.SetBool("IsMoving", true);
        }
        else
        {
            animator.SetBool("IsMoving", false);
        }

        if (state == State.Patrol && player == null)
        {
            Patrol();
        }
        if (player)
        {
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
                }
            }
            else if (state == State.Chase) // CHASE PART
            {
                if (dist > loseRadius)
                {
                    state = State.Patrol;
                    agent.speed = patrolSpeed;
                    GoToWaypoint();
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
            Debug.Log("player attacking..");
            float dist = Vector2.Distance(transform.position, player.position);
            if (_isAttacking)
            {
                attackRange.enabled = true;
                _meleeTimer = 0.1f;
                animator.SetBool("IsAttacking", true);
                _isAttacking = true;

            }
            else
            {
                attackRange.enabled = false;
                _meleeTimer = 1.0f;
                animator.SetBool("IsAttacking", false);
                _isAttacking = false;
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
        _player.AddToInventory(_itemDrop);
        StartCoroutine(Wait(3f, gameObject));
    }
}
