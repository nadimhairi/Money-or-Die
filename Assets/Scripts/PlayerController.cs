using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] public float speed = 5f;
    [SerializeField] public Sprite spriteUp;
    [SerializeField] public Sprite spriteDown;
    [SerializeField] public Sprite spriteSide;
    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private Vector2 movement;
    [SerializeField] private GameManager gameManager;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        rb.gravityScale = 0f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

    }

    public void DisableControl()
    {
        this.enabled = false;
        movement = Vector2.zero;
    }

    public void EnableControl()
    {
        this.enabled = true;
    }

    void Update()
    {
        // read input
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");

        // flip sprite when moving left/right (keeps last facing when idle)
        if (movement.x < 0f) sr.flipX = false;
        else if (movement.x > 0f) sr.flipX = true;

        // assign sprites from Inspector
        if (movement.y < 0f && spriteDown != null) sr.sprite = spriteDown;
        else if (movement.y > 0f && spriteUp != null) sr.sprite = spriteUp;
        else if (movement.x != 0f && spriteSide != null) sr.sprite = spriteSide;

        // normalize to keep diagonal speed consistent
        if (movement.sqrMagnitude > 1f)
            movement = movement.normalized;
    }

    void FixedUpdate()
    {
        // move the rigidbody
        rb.MovePosition(rb.position + movement * speed * Time.fixedDeltaTime);
    }

    public void TakeDamage(int damage)
    {
        gameManager.TakeDamage(damage);
        Debug.Log("Player took " + damage + " damage. Current health: " + gameManager.health);
    }
}
