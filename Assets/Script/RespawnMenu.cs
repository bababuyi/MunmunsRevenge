using UnityEngine;
using UnityEngine.SceneManagement;

public class RespawnMenu : MonoBehaviour
{
    public GameObject RespawnPanel;
    private GameObject player;

    void Start()
    {
        if (RespawnPanel) RespawnPanel.SetActive(false);
        player = GameObject.FindGameObjectWithTag("Player");
    }

    public void Show()
    {
        if (RespawnPanel) RespawnPanel.SetActive(true);
        Time.timeScale = 0f;
    }

    public void Respawn()
    {
        if (player == null) player = GameObject.FindGameObjectWithTag("Player");

        // Try GameManager respawn first
        if (GameManager.Instance != null && player != null)
        {
            RespawnPanel.SetActive(false);
            Time.timeScale = 1f;
            GameManager.Instance.RespawnPlayer(player);
        }
        else
        {
            // fallback: reload current scene
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }

    public void Quit()
    {
        Application.Quit();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
