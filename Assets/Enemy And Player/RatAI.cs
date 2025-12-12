using UnityEngine;

[RequireComponent(typeof(Collider))]
public class RatAI : MonoBehaviour
{
    public Transform target;
    public float speed = 3f;
    public float attackRange = 1.2f;
    public float damage = 10f;
    public float attackCooldown = 1.25f;

    float lastAttackTime;

    void Start()
    {
        if (target == null)
        {
            var player = GameObject.FindGameObjectWithTag("Player");
            if (player) target = player.transform;
        }
    }

    void Update()
    {
        if (target == null) return;

        Vector3 dir = (target.position - transform.position);
        dir.y = 0f;
        if (dir.sqrMagnitude > 0.001f)
        {
            transform.position = Vector3.MoveTowards(transform.position, transform.position + dir.normalized, speed * Time.deltaTime);
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(dir.normalized), Time.deltaTime * 8f);
        }

        float dist = Vector3.Distance(transform.position, target.position);
        if (dist <= attackRange && Time.time >= lastAttackTime + attackCooldown)
        {
            var health = target.GetComponent<HealthScript>();
            if (health != null)
            {
                health.TakeDamage(damage);
                lastAttackTime = Time.time;
            }
        }
    }
}
