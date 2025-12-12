using UnityEngine;
using UnityEngine.SceneManagement;

public class WinMenu : MonoBehaviour
{
    public GameObject WinPanel;

    void Start()
    {
        if (WinPanel) WinPanel.SetActive(false);
    }

    public void ShowWin()
    {
        if (WinPanel) WinPanel.SetActive(true);
    }

    public void MainMenu()
    {
        SceneManager.LoadScene(0); // scene 0 = main menu by convention
    }

    public void Quit()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
