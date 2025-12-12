using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyHealthScript : MonoBehaviour
{
    public float MaxHealth;
    [SerializeField] public float CurrentHealth;

    void Start()
    {
        CurrentHealth = MaxHealth;
    }

    public void TakeDamage(float amount)
    {
        CurrentHealth -= amount;

        if (CurrentHealth <= 0)
        {
            Debug.Log("You have DIED!");
            Destroy(gameObject); // Destroy the GameObject when health reaches zero
        }
    }
}
