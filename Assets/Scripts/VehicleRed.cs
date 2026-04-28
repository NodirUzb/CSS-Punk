using UnityEngine;
using UnityEngine.UI;

public class VehicleRed : MonoBehaviour
{
    public float speedPlus;
    private float speedForce;
    public float timeUp;
    private float speedUp;
    private bool fly;
    private bool up;
    private bool vehicleKey = false;

    public Text text;
    public Text textE;

    private Animator animator;
    private GameObject player;

    public AudioSource flyAudio;
    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    private void Start()
    {
        player = GameObject.FindWithTag("Player");
        if (player == null) return;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            KeyOfVehicle key = other.GetComponent<KeyOfVehicle>();
            if (key != null && key.key)
            {
                vehicleKey = true;
            }
        }
    }

    private void Update()
    {

        if (vehicleKey && Input.GetKeyDown(KeyCode.E))
        {
            animator.Play("TransportFliesAway");
            flyAudio.Play();
            Invoke(nameof(VehicleStart), 3f);
        }

        if (fly)
        {
            speedForce += speedPlus * Time.deltaTime;

            transform.position += Vector3.left * speedForce * Time.deltaTime;
        }

        if (up)
        {
            speedUp += speedPlus * Time.deltaTime;

            transform.position += Vector3.up * speedUp * Time.deltaTime;
        }

        KeyOfVehicle vehicle = player.GetComponent<KeyOfVehicle>();
        if (vehicle == null) return;

        if (vehicle.key)
        {
            text.gameObject.SetActive(false);
            textE.gameObject.SetActive(true);
        }
    }

    private void VehicleStart()
    {
        fly = true;
        Invoke(nameof(VehicleUp), timeUp);
        Invoke(nameof(SceneWin), timeUp * 1.5f);
    }

    private void VehicleUp()
    {
        up = true;
    }

    private void SceneWin()
    {
        Time.timeScale = 0f;
        ControlPanelsGame panelGame = FindObjectOfType<ControlPanelsGame>();

        panelGame.PlayerWin();
    }
}