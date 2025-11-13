using UnityEngine;

public class PlayerClimb : MonoBehaviour
{
    [Header("Movement")]
    public float climbSpeed = 4f;
    
    [Header("Shield")]
    public bool isShielded = false;
    
    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private bool isClimbing = false;
    private Vector2 climbDirection;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    void Update()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        float moveY = Input.GetAxisRaw("Vertical");

        if (moveX != 0 || moveY != 0)
        {
            isClimbing = true;
            climbDirection = new Vector2(moveX, moveY).normalized;
        }
        else
        {
            isClimbing = false;
        }
    }

    void FixedUpdate()
{
    if (isClimbing)
    {
        rb.velocity = climbDirection * climbSpeed * 0.9f;  // 10% sekinroq
        rb.angularVelocity = 0f;
    }
    else
    {
        rb.velocity = Vector2.zero;
        rb.angularVelocity = 0f;
    }
}

    public void ActivateShield(float duration)
    {
        isShielded = true;
        sr.color = Color.cyan;
        Invoke("DeactivateShield", duration);
    }

    void DeactivateShield()
    {
        isShielded = false;
        sr.color = Color.white;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Lava") || collision.CompareTag("Spike"))
        {
            if (!isShielded)
            {
                GameManager.Instance?.GameOver();
            }
        }
        else if (collision.CompareTag("Shield"))
        {
            ActivateShield(5f);
            Destroy(collision.gameObject);
        }
    }
}