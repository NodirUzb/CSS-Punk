using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float speed;
    public float destroyTime;
    public bool bulletExplodes;

    private Rigidbody2D rb;
    private int direction = 1;
    private Faction ownerFaction;
    private int damage;
    private float recoilPower;
    private Animator animator;

    public AudioSource boomAudio;

    private void Start()
    {
        Invoke(nameof(DestroyBullet), destroyTime);
    }
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }
    public void SetDirection(int dir, int power, float recPower)
    {
        direction = dir;
        damage = power;
        recoilPower = recPower;
        rb.velocity = Vector2.right * direction * speed;

        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * direction;
        transform.localScale = scale;
    }

    public void SetOwner(Faction faction)
    {
        ownerFaction = faction;
    }

    public enum Faction
    {
        Player,
        Enemy
    }

    public void DestroyBullet()
    {
        if (bulletExplodes)
        {
            rb.velocity = Vector2.zero;
            animator.SetTrigger("isBoom");
            boomAudio.Play();
            return;
        }

        DestroyObj();
    }

    public void DestroyObj()
    {
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Health health = collision.GetComponent<Health>();
        if (health == null) return;

        FactionHolder factionHolder = collision.GetComponent<FactionHolder>();
        if (factionHolder == null) return;

        if (factionHolder.faction == ownerFaction) return;

        health.TakeDamage(damage);
        health.Hurt(recoilPower, direction);

        Transform player = GameObject.FindGameObjectWithTag("Player").transform;

        EnemyController enemy = collision.GetComponent<EnemyController>();
        if (enemy != null && ownerFaction == Faction.Player)
        {
            enemy.OnHitByBullet(player);
        }

        EnemyFlyController enemyFly = collision.GetComponent<EnemyFlyController>();
        if (enemyFly != null && ownerFaction == Faction.Player)
        {
            enemyFly.OnHitByBullet(player);
        }

        DestroyBullet();
    }
}