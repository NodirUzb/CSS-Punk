using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ControlPanelsGame : MonoBehaviour
{
    public Text textFromUnknown;
    public string[] textsFromUnknown;

    private Animator anim;
    private bool pause = false;

    public Text timeText;
    private float currentTime;

    public Text kills;
    private float currentKills;

    public Text score;
    private float currentScore;

    private void Awake()
    {
        anim = GetComponent<Animator>();
        anim.Play("PanelGame");
        anim.updateMode = AnimatorUpdateMode.UnscaledTime;
    }

    public void Update()
    {
        if (Input.GetKeyUp(KeyCode.Escape))
        {
            ButtonPause();
        }

        currentTime += Time.deltaTime;

        int minutes = Mathf.FloorToInt(currentTime / 60);
        int seconds = Mathf.FloorToInt(currentTime % 60);

        timeText.text = string.Format("Time: {0:00}:{1:00}", minutes, seconds);
    }

    public void ButtonPause()
    {
        if (!pause)
        {
            anim.Play("PanelPauseOpen");
            Time.timeScale = 0f;
            pause = true;
        }
        else
        {
            int random = Random.Range(0, textsFromUnknown.Length);
            textFromUnknown.text = textsFromUnknown[random];

            anim.Play("PanelPauseClose");
            Time.timeScale = 1f;
            pause = false;
        }
    }

    public void ButtonMenu()
    {
        SceneManager.LoadScene(0);
        Time.timeScale = 1f;
    }

    public void ButtonRepeat()
    {
        SceneManager.LoadScene(1);
        Time.timeScale = 1f;
    }

    public void AddKill(int points)
    {
        currentKills += 1;
        currentScore += points;

        kills.text = "Kills:" + currentKills;
        score.text = "Score:" + currentScore;
    }

    public void PlayerDead()
    {
        GameManager.Instance.currentTime = currentTime;
        GameManager.Instance.currentKills = currentKills;
        GameManager.Instance.currentScore = currentScore;

        SceneManager.LoadScene(2);
    }

    public void PlayerWin()
    {
        GameManager.Instance.currentTime = currentTime;
        GameManager.Instance.currentKills = currentKills;
        GameManager.Instance.currentScore = currentScore;

        SceneManager.LoadScene(3);
    }
}