using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTransition : MonoBehaviour
{
    public string SceneName;
    public int SceneIndex = -1;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (!string.IsNullOrEmpty(SceneName))
            SceneManager.LoadScene(SceneName);
        else if (SceneIndex >= 0)
            SceneManager.LoadScene(SceneIndex);
    }
}
