using System.Collections;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public float speed;

    public int power;
    public float recoilPower;
    public float shootDelay;
    public bool patrolling = false;
    public float patrollingTime;
    public bool canBeHurt = true;
    private int randomPatrolling;
    public bool damageTouch;
    public float touchDamagePerSecond;

    public GameObject bullet;
    public Transform firePoint;
    public Canvas canvas;
    private Transform playerTransform;
    private Animator animator;
    private bool shooter;
    private bool isShooting = false;
    private bool isHit = false;
    private bool isHurt = false;

    public AudioSource shootAudio;
    public AudioSource hurtAudio;
    private void Start()
    {
        animator = GetComponent<Animator>();
        transform.SetParent(null, true);
        transform.localScale = new Vector3(1f, 1f, 1f);
        StartCoroutine(ShootLoop());
        StartCoroutine(Patrolling());
    }
    void Update()
    {
        if (isHit && !isShooting && !isHurt)
        {
            animator.SetBool("isRun", true);
            MoveTowardsPlayer();
        }
        else
        {
            animator.SetBool("isRun", false);
        }

        if (!patrolling) return;


        if (randomPatrolling == 0)
        {
            
        }
        else if (randomPatrolling == 1)
        {
            animator.SetBool("isRun", true);
            transform.position += Vector3.right * speed / 2 * Time.deltaTime;
            transform.localScale = new Vector3(1f, 1f, 1f);
            canvas.transform.localScale = new Vector3(0.01f, 0.01f, 0.01f);
        }
        else
        {
            animator.SetBool("isRun", true);
            transform.position += Vector3.left * speed / 2 * Time.deltaTime;
            transform.localScale = new Vector3(-1f, 1f, 1f);
            canvas.transform.localScale = new Vector3(-0.01f, 0.01f, 0.01f);
        }
    }

    private void MoveTowardsPlayer()
    {
        LookAtPlayer();

        Vector3 targerPos = new Vector3(playerTransform.position.x, transform.position.y, transform.position.z);
        transform.position = Vector3.MoveTowards(transform.position, targerPos, speed * Time.deltaTime);

    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            patrolling = false;
            playerTransform = other.transform;

            LookAtPlayer();
            shooter = true;

            if (isHit)
            {
                animator.SetBool("isRun", false);
                isHit = false;
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            shooter = false;
            isHit = true;
        }
    }

    private IEnumerator ShootLoop()
    {
        while (true)
        {
            if (shooter) Shooter();
            yield return new WaitForSeconds(shootDelay);
        }
    }

    private void Shooter()
    {
        isShooting = true;
        animator.SetTrigger("isShoot");
        shootAudio.Play();

        int dir = transform.localScale.x < 0 ? -1 : 1;
        GameObject bul = Instantiate(bullet, firePoint.position, Quaternion.identity);
        Bullet bulletComp = bul.GetComponent<Bullet>();
        bulletComp.SetDirection(dir, power, recoilPower);
        bulletComp.SetOwner(Bullet.Faction.Enemy);
    }

    public void endShoot()
    {
        isShooting = false;
    }

    private void LookAtPlayer()
    {
        if (playerTransform.position.x > transform.position.x)
        {
            transform.localScale = new Vector3(1f, 1f, 1f);
            canvas.transform.localScale = new Vector3(0.01f, 0.01f, 0.01f);
        }
        else
        {
            transform.localScale = new Vector3(-1f, 1f, 1f);
            canvas.transform.localScale = new Vector3(-0.01f, 0.01f, 0.01f);
        }
    }

    public void OnHitByBullet(Transform playerTransf)
    {
        patrolling = false;
        playerTransform = playerTransf;
        isHit = true;
    }

    public void OnHurt()
    {
        hurtAudio.Play();
        if (!canBeHurt) return;

        animator.SetTrigger("isHurt");
        isHurt = true;
        shooter = false;
        isShooting = false;
    }

    public void EndHurt()
    {
        if (!canBeHurt) return;

        isHurt = false;
        shooter = true;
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
