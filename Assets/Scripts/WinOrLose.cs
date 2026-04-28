using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class WinOrLose : MonoBehaviour
{
    public Text textFromUnknown;
    public string[] textsFromUnknown;

    public Text timeText;
    public Text kills;
    public Text score;

    private void Start()
    {
        Time.timeScale = 1;

        float currentTime = GameManager.Instance.currentTime;
        float currentKills = GameManager.Instance.currentKills;
        float currentScore = GameManager.Instance.currentScore;

        int minutes = Mathf.FloorToInt(currentTime / 60);
        int seconds = Mathf.FloorToInt(currentTime % 60);
        timeText.text = string.Format("Time: {0:00}:{1:00}", minutes, seconds);

        kills.text = "Kills:" + currentKills.ToString();
        score.text = "Score:" + currentScore.ToString();

        int random = Random.Range(0, textsFromUnknown.Length);
        textFromUnknown.text = textsFromUnknown[random];
    }

    public void ButtonMenu()
    {
        SceneManager.LoadScene(0);
    }

    public void ButtonRepeat()
    {
        SceneManager.LoadScene(1);
    }
}