using UnityEngine;

public class MedKit : MonoBehaviour
{
    public int bonusHealth;
    public AudioSource bonusAudio;
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Health health = other.GetComponent<Health>();
            if (health == null) return;
            bonusAudio.Play();
            health.TakeDamage(-bonusHealth);
            Invoke(nameof(DestroyObj), 0.25f);
        }
    }

    private void DestroyObj()
    {
        Destroy(gameObject);
    }
}
