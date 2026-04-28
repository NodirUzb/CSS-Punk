using UnityEngine;
using UnityEngine.UI;

public class Health : MonoBehaviour
{
    public float health;
    public float currentHealth;

    public int scores;
    public float minPosY;
    public bool canBeKnockback;
    public bool boss = false;
    public static bool bossDead = false;

    public Slider healthBar;
    private Animator animator;
    private Rigidbody2D rb;
    private Transform position;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();

        currentHealth = health;
        if (healthBar != null)
        {
            healthBar.maxValue = health;
            healthBar.value = currentHealth;
        }
    }

    public void Update()
    {
        if (transform.position.y < minPosY)
        {
            scores = 0;
            Dead();
        }
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        currentHealth = Mathf.Max(currentHealth, 0);

        if (healthBar != null)
        {
            healthBar.value = currentHealth;
        }

        if (currentHealth <= 0)
        {
            Dead();
        }

        if (currentHealth > health)
        {
            currentHealth = health;
        }
    }

    void Dead()
    {
        ControlPanelsGame panelGame = FindObjectOfType<ControlPanelsGame>();

        if (panelGame != null)
        {
            if (CompareTag("Player"))
            {
                Time.timeScale = 0;
                panelGame.PlayerDead();
            }
            else
            {
                panelGame.AddKill(scores);

                if (boss)
                {
                    bossDead = true;
                }

                Destroy(gameObject);
            }
        }
    }

    public void Hurt(float recoil, int hitDirection)
    {
        if (!canBeKnockback) recoil = 0;

        transform.position += new Vector3(recoil * hitDirection, 0, 0);

        PlayerController player = GetComponent<PlayerController>();
        if (player != null)
            player.OnHurt();

        EnemyController enemy = GetComponent<EnemyController>();
        if (enemy != null)
            enemy.OnHurt();

        EnemyFlyController enemyFly = GetComponent<EnemyFlyController>();
        if (enemyFly != null)
            enemyFly.OnHurt();
    }
}
