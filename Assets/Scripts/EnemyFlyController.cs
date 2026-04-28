using System.Collections;
using UnityEngine;

public class EnemyFlyController : MonoBehaviour
{
    public float speedX = 3f;
    public float speedY = 3f;
    public float yOffset;
    public float tolerance;
    public float yReactDelay;

    public int power;
    public float recoilPower;
    public float shootDelay = 1f;
    public bool patrollingFly = false;
    public float patrollingTime;
    private int randomPatrolling;

    public GameObject bullet;
    public Transform firePoint;
    public Canvas canvas;
    private Transform player;
    private Animator animator;
    private bool shooter = false;
    private bool playerInZone = false;
    private Coroutine shootCoroutine;
    private bool waitingForY = false;
    private float targetY;

    public AudioSource shootAudio;
    public AudioSource hurtAudio;

    private void Start()
    {
        animator = GetComponent<Animator>();
        shootCoroutine = StartCoroutine(ShootLoop());
        transform.SetParent(null, true);
        transform.localScale = new Vector3(1f, 1f, 1f);
        StartCoroutine(Patrolling());
    }

    private void Update()
    {
        if (player != null)
        {
            float desiredY = player.position.y + yOffset;

            if (Mathf.Abs(desiredY - transform.position.y) > tolerance && !waitingForY)
            {
                targetY = desiredY;
                StartCoroutine(DelayMoveY());
            }

            float newX = playerInZone ? transform.position.x : Mathf.MoveTowards(transform.position.x, player.position.x, speedX * Time.deltaTime);

            transform.position = new Vector3(newX, transform.position.y, transform.position.z);

            shooter = playerInZone && Mathf.Abs(transform.position.y - (player.position.y + yOffset)) < tolerance;

            LookAtPlayer();
        }

        if (!patrollingFly) return;

        if (randomPatrolling == 0)
        {

        }
        else if (randomPatrolling == 1)
        {
            transform.position += Vector3.right * speedX * Time.deltaTime;
            transform.localScale = new Vector3(-1f, 1f, 1f);
            canvas.transform.localScale = new Vector3(-0.01f, 0.01f, 0.01f);
        }
        else
        {
            transform.position += Vector3.left * speedX * Time.deltaTime;
            transform.localScale = new Vector3(1f, 1f, 1f);
            canvas.transform.localScale = new Vector3(0.01f, 0.01f, 0.01f);
        }
    }

    private IEnumerator DelayMoveY()
    {
        waitingForY = true;
        yield return new WaitForSeconds(yReactDelay);

        while (Mathf.Abs(transform.position.y - targetY) > 0.01f)
        {
            transform.position = new Vector3(transform.position.x,
                Mathf.MoveTowards(transform.position.y, targetY, speedY * Time.deltaTime),
                transform.position.z);
            yield return null;
        }
        waitingForY = false;
    }

    private void LookAtPlayer()
    {
        if (player == null) return;

        if (player.position.x > transform.position.x)
        {
            if (transform.localScale.x == 1) animator.SetTrigger("isTurn");
            transform.localScale = new Vector3(-1f, 1f, 1f);
            canvas.transform.localScale = new Vector3(-0.01f, 0.01f, 0.01f);
        }
        else
        {
            if (transform.localScale.x == -1) animator.SetTrigger("isTurn");
            transform.localScale = new Vector3(1f, 1f, 1f);
            canvas.transform.localScale = new Vector3(0.01f, 0.01f, 0.01f);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            patrollingFly = false;
            player = other.transform;
            playerInZone = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerInZone = false;
            shooter = false;
        }
    }

    public void OnHitByBullet(Transform playerTransform)
    {
        patrollingFly = false;
        player = playerTransform;
    }

    private IEnumerator ShootLoop()
    {
        while (true)
        {
            if (shooter) Shoot();
            yield return new WaitForSeconds(shootDelay);
        }
    }

    private void Shoot()
    {
        if (player == null || firePoint == null || bullet == null) return;

        shootAudio.Play();

        int dir = transform.localScale.x < 0 ? 1 : -1;
        GameObject bul = Instantiate(bullet, firePoint.position, Quaternion.identity);

        Bullet bulletComp = bul.GetComponent<Bullet>();
        bulletComp.SetDirection(dir, power, recoilPower);
        bulletComp.SetOwner(Bullet.Faction.Enemy);
    }

    public void OnHurt()
    {
        hurtAudio.Play();
    }

    private IEnumerator Patrolling()
    {
        while (true)
        {
            yield return new WaitForSeconds(5f);
            randomPatrolling = Random.Range(0, 3);
        }
    }
}