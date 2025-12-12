using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RaycastAttack : MonoBehaviour
{
    // Damage amount per attack
    public float damageAmount = 10f;
    public float attackRange = 5f;

    // Update is called once per frame
    void Update()
    {
        // For testing purposes, you can call the Attack method in response to player input or other events.
        if (Input.GetMouseButtonDown(0)) // Assuming left mouse button triggers the attack
        {
            Attack();
        }
    }

    // Method to perform the attack using raycasting
    void Attack()
    {
        // Raycast forward from the player's position and check for hits
        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hitInfo;

        if (Physics.Raycast(ray, out hitInfo, attackRange))
        {
            // Check if the object hit has a HealthScript component
            EnemyHealthScript targetHealth = hitInfo.collider.GetComponent<EnemyHealthScript>();

            if (targetHealth != null)
            {
                // Inflict damage on the target
                targetHealth.TakeDamage(damageAmount);
            }
        }
    }
}
