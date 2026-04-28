using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class ControlPanels : MonoBehaviour
{
    public Text textFromUnknown;
    public string[] textsFromUnknown;

    private Animator animator;
    void Start()
    {
        animator = GetComponent<Animator>();
        OpenMenu();
    }

    void OpenMenu()
    {
        animator.Play("PanelMenuOpen");
    }

    public void ButtonPlay()
    {
        animator.Play("PanelMenuClose");
        Invoke(nameof(GameOpen), 0.5f);
    }

    void GameOpen()
    {
        animator.Play("PanelGameOpen");
        Invoke(nameof(OpenGameScene), 0.625f);
    }

    void OpenGameScene()
    {
        SceneManager.LoadScene(1);
    }

    public void ButtonSettings()
    {
        animator.Play("PanelMenuClose");
        Invoke(nameof(OpenSettings), 0.5f);
    }

    void OpenSettings()
    {
        animator.Play("PanelSettingsOpen");
    }

    public void ButtonSettingsBack()
    {
        animator.Play("PanelSettingsClose");
        Invoke(nameof(OpenMenu), 0.5f);
    }

    public void PanelQuit()
    {
        int random = Random.Range(0, textsFromUnknown.Length);
        textFromUnknown.text = textsFromUnknown[random];
    }

    public void ButtonQuitYes()
    {
        Application.Quit();
    }

    public void ButtonAbout()
    {
        animator.Play("PanelMenuClose");
        Invoke(nameof(OpenAbout), 0.5f);
    }

    void OpenAbout()
    {
        animator.Play("PanelAboutOpen");
    }

    public void ButtonTG()
    {
        Application.OpenURL("https://t.me/Nodir_Beka");
    }

    public void ButtonAboutBack()
    {
        animator.Play("PanelAboutClose");
        Invoke(nameof(OpenMenu), 0.5f);
    }
}
