using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Pathfinding;

public class Customer : MonoBehaviour
{
    private AIDestinationSetter destinationSetter;
    private AIPath aiPath;
    [SerializeField] private Sprite spriteUp;
    [SerializeField] private Sprite spriteDown;
    [SerializeField] private Sprite spriteSide;
    [SerializeField] private Sprite spriteUpAngry;
    [SerializeField] private Sprite spriteDownAngry;
    [SerializeField] private Sprite spriteSideAngry;
    public int moneyAmount = 10;
    public float approachability = 1f;
    public int damageAmount = 10;
    public bool isAttacking = false;
    public bool isChasing = false;
    public bool isAngry = false;
    public bool isSatisfied = false;

    [Header("Interaction")]
    private DealMiniGame dealMiniGame;
    private bool playerInRange = false;
    private bool returningToDestroyPoint = false;

    [SerializeField] private float attackInterval = 2f;
    private float attackCooldown = 0f;
    private GameManager gameManager;

    private SpriteRenderer sr;

    [Header("Patrol")]
    [SerializeField] public Transform[] patrolPoints;
    [SerializeField] private float patrolPointReachedDistance = 0.4f;
    [SerializeField] private float patrolWaitTime = 0f;
    [SerializeField] private float patrolRadius = 4f;

    private Vector3 patrolTargetPosition;

    [SerializeField] public Transform destroyPoint;


    [Header("Chase")]
    [SerializeField] public Transform chaseTarget;
    [SerializeField] private float chaseRadius = 3f;
    [SerializeField] private float chaseStopRadius = 4f;

    private int patrolIndex;
    private float patrolWaitUntil = -1f;

    private void Start()
    {
        destinationSetter = GetComponent<AIDestinationSetter>();
        aiPath = GetComponent<AIPath>();
        sr = GetComponent<SpriteRenderer>();
        // isAngry = true; // Set to true by default for testing purposes

        if (patrolPoints.Length == 0)
        {
            SetRandomPatrolPosition();
        }
        else
        {
            PickRandomPatrolPoint();
        }

        if (chaseTarget == null)
        {
            chaseTarget = destinationSetter.target;
        }

        gameManager = FindObjectOfType<GameManager>();
        dealMiniGame = GetComponent<DealMiniGame>();
    }

    // Update is called once per frame
    private void Update()
    {
        if (returningToDestroyPoint)
        {
            if (destroyPoint != null && Vector2.Distance(transform.position, destroyPoint.position) <= 0.2f)
            {
                Destroy(gameObject);
                return;
            }

            UpdateSprite();
            return;
        }

        if (playerInRange && Input.GetKeyDown(KeyCode.Space) && !isAngry && dealMiniGame != null && dealMiniGame.GetCurrentState() == DealMiniGame.State.Idle)
        {
            DissableCustomerMovement();
            dealMiniGame.StartMiniGame();
            return;
        }

        if (chaseTarget != null)
        {
            float distToChase = Vector2.Distance(transform.position, chaseTarget.position);

            if (!isChasing && distToChase <= chaseRadius)
            {
                isChasing = true;
            }
            else if (isChasing && distToChase > chaseStopRadius)
            {
                isChasing = false;
                PickRandomPatrolPoint();
            }
        }

        if (isAngry && isChasing && chaseTarget != null)
        {
            destinationSetter.target = chaseTarget;
        }
        else
        {
            UpdatePatrol();
        }

        UpdateSprite();
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isAttacking = true;
            attackCooldown = attackInterval;
            playerInRange = true;
        }
    }

    void OnTriggerStay2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (isAttacking && isAngry)
            {
                attackCooldown -= Time.deltaTime;
                if (attackCooldown <= 0f)
                {
                    PlayerController player = other.GetComponent<PlayerController>();
                    if (player != null)
                    {
                        player.TakeDamage(damageAmount);
                        attackCooldown = attackInterval;
                    }
                }
            }

        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isAttacking = false;
            attackCooldown = 0f;
            playerInRange = false;
        }
    }

    private void DissableCustomerMovement()
    {
        if (aiPath != null)
        {
            aiPath.canMove = false;
            aiPath.destination = transform.position;
        }

        if (destinationSetter != null)
        {
            destinationSetter.target = null;
        }
    }

    private void EnableCustomerMovement()
    {
        if (aiPath != null)
        {
            aiPath.canMove = true;
        }
    }

    public void OnDealSuccess()
    {
        isSatisfied = true;
        returningToDestroyPoint = true;
        playerInRange = false;

        if (gameManager != null)
        {
            gameManager.AddMoney(moneyAmount);
        }

        if (destinationSetter != null && destroyPoint != null)
        {
            destinationSetter.target = destroyPoint;
        }

        if (aiPath != null)
        {
            aiPath.canMove = true;
            aiPath.destination = destroyPoint != null ? destroyPoint.position : transform.position;
            aiPath.SearchPath();
        }
    }

    public void OnDealFailure()
    {
        isAngry = true;
        EnableCustomerMovement();
    }

    private void UpdatePatrol()
    {
        if (patrolPoints.Length > 0)
        {
            Transform currentPatrolPoint = patrolPoints[patrolIndex];
            destinationSetter.target = currentPatrolPoint;

            float distance = Vector2.Distance(transform.position, currentPatrolPoint.position);
            if (distance <= patrolPointReachedDistance)
            {
                PickRandomPatrolPoint();
                destinationSetter.target = patrolPoints[patrolIndex];
            }
        }
        else
        {
            destinationSetter.target = null;
            if (aiPath != null)
            {
                aiPath.destination = patrolTargetPosition;
                aiPath.SearchPath();
            }

            float distance = Vector2.Distance(transform.position, patrolTargetPosition);
            if (distance <= patrolPointReachedDistance)
            {
                SetRandomPatrolPosition();
            }
        }
    }

    private void PickRandomPatrolPoint()
    {
        if (patrolPoints.Length == 0) return;

        int nextIndex = Random.Range(0, patrolPoints.Length);
        if (patrolPoints.Length > 1)
        {
            while (nextIndex == patrolIndex)
            {
                nextIndex = Random.Range(0, patrolPoints.Length);
            }
        }

        patrolIndex = nextIndex;
    }

    private void SetRandomPatrolPosition()
    {
        Vector2 randomCircle = Random.insideUnitCircle * patrolRadius;
        patrolTargetPosition = transform.position + (Vector3)randomCircle;

        if (aiPath != null)
        {
            aiPath.destination = patrolTargetPosition;
            aiPath.SearchPath();
        }
    }

    private void UpdateSprite()
    {
        Vector2 direction = Vector2.zero;

        if (destinationSetter.target != null)
        {
            direction = (Vector2)destinationSetter.target.position - (Vector2)transform.position;
        }
        else if (aiPath != null)
        {
            direction = aiPath.desiredVelocity;
        }

        if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
        {
            if (direction.x < 0f) sr.flipX = false;
            else if (direction.x > 0f) sr.flipX = true;

            if (spriteSide != null && !isAngry) sr.sprite = spriteSide;
            else if (spriteSideAngry != null && isAngry) sr.sprite = spriteSideAngry;
        }
        else
        {
            if (direction.y < 0f && spriteDown != null && !isAngry) sr.sprite = spriteDown;
            else if (direction.y > 0f && spriteUp != null && !isAngry) sr.sprite = spriteUp;
            else if (direction.y < 0f && spriteDownAngry != null && isAngry) sr.sprite = spriteDownAngry;
            else if (direction.y > 0f && spriteUpAngry != null && isAngry) sr.sprite = spriteUpAngry;
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = new Color(1f, 0.2f, 0.2f, 0.25f);
        Gizmos.DrawSphere(transform.position, chaseRadius);
        Gizmos.color = new Color(1f, 0.6f, 0.2f, 0.2f);
        Gizmos.DrawWireSphere(transform.position, chaseStopRadius);
    }
}
