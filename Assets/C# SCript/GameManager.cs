using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    private Vector3 lastCheckpointPosition;
    private Quaternion lastCheckpointRotation;
    private bool hasCheckpoint = false;

    private void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    public void SetCheckpoint(Transform checkpoint)
    {
        lastCheckpointPosition = checkpoint.position;
        lastCheckpointRotation = checkpoint.rotation;
        hasCheckpoint = true;
    }

    public void RespawnPlayer(GameObject player)
    {
        // If a checkpoint exists, move player there; otherwise reload the scene
        if (hasCheckpoint && player != null)
        {
            player.transform.position = lastCheckpointPosition;
            player.transform.rotation = lastCheckpointRotation;

            // Make sure physics resets
            Rigidbody rb = player.GetComponent<Rigidbody>();
            if (rb) { rb.velocity = Vector3.zero; rb.angularVelocity = Vector3.zero; }

            // Reset player health if a health component exists
            var health = player.GetComponent<HealthScript>();
            if (health) health.ResetHealth();
        }
        else
        {
            // Reload current scene
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        Time.timeScale = 1f;
    }

    public void ShowRespawnUI()
    {
        Time.timeScale = 0f;
    }
}
