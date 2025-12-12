using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyAttack : MonoBehaviour
{
    public float damageAmount = 10f;
    public float attackRange = 5f;
    public float attackCooldown = 2f;

    private Transform target;
    private float lastAttackTime;

    void Start()
    {
        target = FindObjectOfType<HealthScript>().transform; // Adjust as needed
        lastAttackTime = -attackCooldown;
    }

    void Update()
    {
        if (target != null && Time.time - lastAttackTime > attackCooldown)
        {
            float distanceToTarget = Vector3.Distance(transform.position, target.position);

            if (distanceToTarget <= attackRange)
            {
                Attack();
            }
        }
    }

    void Attack()
    {
        Vector3 direction = (target.position - transform.position).normalized;
        Ray ray = new Ray(transform.position, direction);

        // Debug ray visualization
        Debug.DrawRay(ray.origin, ray.direction * attackRange, Color.red);

        RaycastHit hitInfo;

        if (Physics.Raycast(ray, out hitInfo, attackRange))
        {
            Debug.Log("Hit: " + hitInfo.collider.name + " at distance: " + hitInfo.distance);

            HealthScript targetHealth = hitInfo.collider.GetComponent<HealthScript>();

            if (targetHealth != null)
            {
                targetHealth.TakeDamage(damageAmount);
                Debug.Log("Inflicted damage on " + targetHealth.gameObject.name);
                lastAttackTime = Time.time;
            }
        }
        else
        {
            Debug.Log("No hit");
        }
    }
}
