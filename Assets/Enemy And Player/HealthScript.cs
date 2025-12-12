using UnityEngine;

public class HealthScript : MonoBehaviour
{
    public float MaxHealth = 100f;
    [SerializeField] private float currentHealth;

    private RespawnMenu respawnMenu;

    void Awake()
    {
        currentHealth = MaxHealth;
    }

    void Start()
    {
        respawnMenu = FindObjectOfType<RespawnMenu>();
    }

    public void ResetHealth()
    {
        currentHealth = MaxHealth;
    }

    public void TakeDamage(float amount)
    {
        if (amount <= 0) return;

        currentHealth -= amount;
        currentHealth = Mathf.Max(0, currentHealth);

        if (currentHealth <= 0)
        {
            OnDeath();
        }
    }

    private void OnDeath()
    {
        Debug.Log("Player died.");

        if (respawnMenu != null)
        {
            respawnMenu.Show(); // activates UI and pauses
        }
        else if (GameManager.Instance != null)
        {
            GameManager.Instance.ShowRespawnUI();
        }
        else
        {
            // Fallback - reload scene
            UnityEngine.SceneManagement.SceneManager.LoadScene(
                UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex);
        }
    }
}
