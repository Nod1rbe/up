using UnityEngine;

public class ShieldPowerup : MonoBehaviour
{
    [Header("Shield Duration")]
    public float duration = 5f;

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerClimb player = collision.GetComponent<PlayerClimb>();
            if (player) player.ActivateShield(duration);
            Destroy(gameObject);
        }
    }
}