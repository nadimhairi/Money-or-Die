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
    public int moneyAmount = 10;
    public float approachability = 1f;
    public int damageAmount = 10;
    public bool isAttacking = false;

    private SpriteRenderer sr;

    [Header("Patrol")]
    [SerializeField] private Transform[] patrolPoints;
    [SerializeField] private float patrolPointReachedDistance = 0.4f;
    [SerializeField] private float patrolWaitTime = 0.5f;

    [Header("Chase")]
    [SerializeField] private Transform chaseTarget;
    [SerializeField] private float chaseRadius = 3f;
    [SerializeField] private float chaseStopRadius = 4f;

    private int patrolIndex;
    private float patrolWaitUntil = -1f;
    private bool isChasing;

    private void Start()
    {
        destinationSetter = GetComponent<AIDestinationSetter>();
        aiPath = GetComponent<AIPath>();
        sr = GetComponent<SpriteRenderer>();

        if (patrolPoints.Length == 0)
        {
            Debug.LogWarning("Customer needs patrol points for random patrol.");
        }
        else
        {
            PickRandomPatrolPoint();
        }

        if (chaseTarget == null)
        {
            chaseTarget = destinationSetter.target;
        }
    }

    // Update is called once per frame
    private void Update()
    {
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

        if (isChasing && chaseTarget != null)
        {
            destinationSetter.target = chaseTarget;
        }
        else
        {
            UpdatePatrol();
        }

        UpdateSprite();
    }

    private void UpdatePatrol()
    {
        if (patrolPoints.Length == 0) return;

        Transform currentPatrolPoint = patrolPoints[patrolIndex];
        destinationSetter.target = currentPatrolPoint;

        float distance = Vector2.Distance(transform.position, currentPatrolPoint.position);

        if (distance <= patrolPointReachedDistance)
        {
            if (patrolWaitUntil < 0f)
            {
                patrolWaitUntil = Time.time + patrolWaitTime;
            }
            else if (Time.time >= patrolWaitUntil)
            {
                patrolWaitUntil = -1f;
                PickRandomPatrolPoint();
            }
        }
        else
        {
            patrolWaitUntil = -1f;
        }
    }

    private void PickRandomPatrolPoint()
    {
        if (patrolPoints.Length == 0) return;
        patrolIndex = Random.Range(0, patrolPoints.Length);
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

            if (spriteSide != null) sr.sprite = spriteSide;
        }
        else
        {
            if (direction.y < 0f && spriteDown != null) sr.sprite = spriteDown;
            else if (direction.y > 0f && spriteUp != null) sr.sprite = spriteUp;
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
