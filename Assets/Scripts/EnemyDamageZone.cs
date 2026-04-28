using UnityEngine;

public class EnemyDamageZone : MonoBehaviour
{
    public float damagePerSecond = 20f;
    private Health health;
    private bool isTouchingPlayer = false;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isTouchingPlayer = true;
            health = other.GetComponent<Health>();
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            isTouchingPlayer = false;
            health = null;
        }
    }

    private void Update()
    {
        if (isTouchingPlayer && isTouchingPlayer && health != null)
        {
            health.TakeDamage(damagePerSecond * Time.deltaTime);
        }
    }
}