using UnityEngine;
using UnityEngine.UI;
using Cinemachine;
using System.Collections;

public class PlayerController : MonoBehaviour
{
    // ===== Параметры движения =====
    public float walkSpeed;
    public float runSpeed;
    public float jumpForce;
    public float falling;

    // ===== Параметры стрельбы =====
    public int power;
    public float recoilPower;
    public GameObject bullet;
    public Text ammoText;
    public float ammoMaxBar;
    public float resetBarTime;
    private float currentAmmo;

    // ===== Коллайдеры =====
    public Collider2D feetCollider;
    public float feetOffsetY;
    private Vector3 feetStartPos;

    // ===== Внутренние состояния =====
    private float move;
    private bool isWalk;
    private bool isRunning;
    private bool isHurt = false;
    private bool isJump = false;
    private bool isReoladed = false;
    private bool shiftRun = false;
    private bool isCrouch = false;
    private bool controlLocked = false;

    // ===== Компоненты =====
    private Animator animator;
    private Rigidbody2D rb;
    private Vector3 originalScale;
    int mask;

    // ===== FirePoints =====
    public Transform firePoint;
    public Transform firePoint_2;
    public Transform firePoint_3;
    public Transform firePoint_4;

    // ==== Cinemachine ====
    public CinemachineVirtualCamera vcam;
    public float setCamY;
    public float speedVCam;
    public float highY;
    public float lowY;

    // ==== Audio ====
    public AudioSource shootAudio;
    public AudioSource jumpAudio;
    public AudioSource fallEnd;
    public AudioSource hurtAudio;
    public AudioSource barTimeAudio;

    public Transform canvas;
    private bool pause;

    private void Awake()
    {
        originalScale = transform.localScale;
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        mask = ~LayerMask.GetMask("Player");
        feetStartPos = feetCollider.transform.localPosition;

        currentAmmo = ammoMaxBar;
        ammoText.text = currentAmmo.ToString();
    }

    private void Update()
    {
        move = Input.GetAxis("Horizontal");

        if (Input.GetKeyDown(KeyCode.LeftControl))
            shiftRun = !shiftRun;

        isWalk = move != 0;
        isRunning = shiftRun;

        animator.SetBool("isWalk", isWalk && !isRunning);
        animator.SetBool("isRun", isWalk && isRunning);

        if (move != 0)
        {
            transform.localScale = new Vector3(
                Mathf.Sign(move) * originalScale.x,
                originalScale.y,
                originalScale.z
            );
        }

        if (transform.localScale.x == -1)
        {
            canvas.transform.localScale = new Vector3(-0.01f, 0.01f, 0.01f);
        }
        else
        {
            canvas.transform.localScale = new Vector3(0.01f, 0.01f, 0.01f);
        }

            // смещаем точку луча немного вниз и влево/вправо
            float rayLength = 1.1f;
        float rayOffset = 0.25f; // ширина луча

        Vector2 feetPos = feetCollider.transform.position;

        // два луча слева и справа (шире, чем один центр)
        RaycastHit2D hitLeft = Physics2D.Raycast(feetPos + Vector2.left * rayOffset, Vector2.down, rayLength, mask);
        RaycastHit2D hitRight = Physics2D.Raycast(feetPos + Vector2.right * rayOffset, Vector2.down, rayLength, mask);

        bool ground = hitLeft.collider != null || hitRight.collider != null;

        // Прыжок
        if (Input.GetKeyDown(KeyCode.Space) && ground && !isJump)
        {
            jumpAudio.Play();
            animator.SetTrigger("isJump");
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
            feetCollider.transform.localPosition = feetStartPos + new Vector3(0, feetOffsetY, 0);
            isJump = true;
        }

        // Приземление
        if (isJump && ground && Mathf.Abs(rb.velocity.y) < 0.01f)
        {
            isJump = false;
        }

        // Плавный возврат коллайдера
        feetCollider.transform.localPosition = Vector3.Lerp(
            feetCollider.transform.localPosition,
            feetStartPos,
            Time.deltaTime * 10f
        );

        animator.SetBool("isFall", rb.velocity.y < falling);

        if (Input.GetKeyDown(KeyCode.Escape)) pause = !pause;

        int dir = transform.localScale.x < 0 ? -1 : 1;

        // ===== Стрельба =====
        bool isFalling = rb.velocity.y < falling;
        if (Input.GetMouseButtonDown(0) && !isHurt && currentAmmo > 0 && !isReoladed && !pause)
        {
            if (!isFalling || (isFalling && isCrouch))
            {
                if (isJump && isCrouch)
                {
                    animator.SetTrigger("isCrouch");
                    Shoot(firePoint_3, dir);
                }
                else if (isJump)
                {
                    animator.SetTrigger("isJumpShoot");
                    Shoot(firePoint_4, dir);
                }
                else if (isCrouch)
                {
                    animator.SetTrigger("isCrouch");
                    Shoot(firePoint_3, dir);
                }
                else if (move != 0 && isRunning)
                {
                    animator.SetTrigger("isRunShoot");
                    Shoot(firePoint_2, dir);
                }
                else
                {
                    animator.SetTrigger("isShoot");
                    Shoot(firePoint, dir);
                }
            }
        }
        else
        {
            animator.SetBool("isRunShoot", false);
        }

        // ===== Перезарядка =====
        if ((Input.GetKeyDown(KeyCode.R) || currentAmmo <= 0) && !isReoladed)
        {
            StartCoroutine(PlayReloadSound());
        }

        // ===== Присед =====
        isCrouch = (Input.GetKey(KeyCode.LeftShift));
        animator.SetBool("isCrouch", isCrouch);

        controlLocked = isHurt || isCrouch;
        if (controlLocked) move = 0;
    }

    private IEnumerator PlayReloadSound()
    {
        barTimeAudio.Play();
        isReoladed = true;
        ammoText.text = "*";

        yield return new WaitForSeconds(resetBarTime);

        ReloadAmmoBar();
        barTimeAudio.Stop();
    }

    private void ReloadAmmoBar()
    {
        currentAmmo = ammoMaxBar;
        ammoText.text = currentAmmo.ToString();
        isReoladed = false;
    }


    private void FixedUpdate()
    {
        if (controlLocked) return;

        float speed = isRunning ? runSpeed : walkSpeed;
        rb.velocity = new Vector2(move * speed, rb.velocity.y);
    }

    private void Shoot(Transform firePoint, int dir)
    {
        shootAudio.Play();
        GameObject bul = Instantiate(bullet, firePoint.position, Quaternion.identity);
        Bullet bulletComp = bul.GetComponent<Bullet>();
        bulletComp.SetDirection(dir, power, recoilPower);
        bulletComp.SetOwner(Bullet.Faction.Player);
        currentAmmo--;
        ammoText.text = currentAmmo.ToString();
    }

    public void OnHurt()
    {
        hurtAudio.Play();
        animator.SetTrigger("isHurt");
        isHurt = true;
    }
    public void EndHurt() => isHurt = false;

    private void LateUpdate()
    {
        var transposer = vcam.GetCinemachineComponent<CinemachineTransposer>();

        float targetY = transform.position.y > setCamY ? lowY : highY;

        Vector3 offset = transposer.m_FollowOffset;
        offset.y = Mathf.Lerp(offset.y, targetY, Time.deltaTime * speedVCam);
        transposer.m_FollowOffset = offset;
    }

    public void FallEnd()
    {
        fallEnd.Play();
    }
}