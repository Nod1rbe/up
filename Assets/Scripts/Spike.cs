using UnityEngine;

public class Spike : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerClimb player = collision.GetComponent<PlayerClimb>();
            if (player && !player.isShielded)
            {
                GameManager.Instance?.GameOver();
            }
        }
    }
}