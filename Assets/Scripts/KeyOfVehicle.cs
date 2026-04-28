using UnityEngine;

public class KeyOfVehicle : MonoBehaviour
{
    public bool key = false;
    private GameObject boss;

    void Start()
    {
        key = false;
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");

        foreach (GameObject obj in enemies)
        {
            Health health = obj.GetComponent<Health>();
            if (health != null && health.boss)
            {
                boss = obj;
                break;
            }
        }
    }

    private void Update()
    {
        if (Health.bossDead)
        {
            key = true;
        }

        if (key && Input.GetKeyDown(KeyCode.E))
        {
            PlayerController player = GetComponent<PlayerController>();
            player.vcam.gameObject.SetActive(false);

            gameObject.SetActive(false);
        }
    }
}