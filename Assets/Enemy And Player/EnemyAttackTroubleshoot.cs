using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAttackTroubleshoot : MonoBehaviour
{
    public float attackRange = 5f;
    public float movementSpeed = 2f;
    public float activationRadius = 10f;
    public Transform target;
    public float damageAmount = 10f;

    private bool activated = false;
    private bool canAttack = true; // Flag to check if the enemy can attack

    void Update()
    {
        if (!activated)
        {
            if (Vector3.Distance(transform.position, target.position) <= activationRadius)
            {
                activated = true;
            }
            else
            {
                return;
            }
        }

        Vector3 directionToTarget = (target.position - transform.position).normalized;
        transform.Translate(directionToTarget * movementSpeed * Time.deltaTime);

        Quaternion targetRotation = Quaternion.LookRotation(directionToTarget, Vector3.up);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * 5f);

        if (Vector3.Distance(transform.position, target.position) <= attackRange && canAttack)
        {
            StartCoroutine(AttackWithDelay());
        }
    }

    IEnumerator AttackWithDelay()
    {
        // Set the flag to false so the enemy won't attack immediately again
        canAttack = false;

        // Your attack logic
        Vector3 direction = (target.position - transform.position).normalized;
        Ray ray = new Ray(transform.position, direction);
        
        
        Debug.DrawRay(ray.origin, ray.direction * attackRange, Color.red);

        RaycastHit hitInfo;
        if (Physics.Raycast(ray, out hitInfo, attackRange))
        {
            Debug.Log("Hit: " + hitInfo.collider.name + " at distance: " + hitInfo.distance);
            HealthScript healthScript = hitInfo.collider.GetComponent<HealthScript>();
            if (healthScript != null)
            {
                healthScript.TakeDamage(damageAmount);
            }
        }
        else
        {
            Debug.Log("No hit");
        }

        // Wait for 2 seconds before allowing the enemy to attack again
        yield return new WaitForSeconds(2f);

        // Set the flag to true so the enemy can attack again after the delay
        canAttack = true;
    }
}
