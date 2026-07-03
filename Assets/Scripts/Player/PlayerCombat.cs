using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    [Header("Combat")]
    [SerializeField] private float attackRange = 2f;
    [SerializeField] private float attackDamage = 20f;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Debug.Log("Attack Button Pressed");
            Attack();
        }
    }

    private void Attack()
    {
        Collider[] hitEnemies = Physics.OverlapSphere(transform.position, attackRange);

        foreach (Collider enemy in hitEnemies)
        {
            Health health = enemy.GetComponent<Health>();

            if (health != null && enemy.CompareTag("Enemy"))
            {
                health.TakeDamage(attackDamage);
                Debug.Log("Enemy Hit!");
            }
        }
    }

    // Draw attack range in Scene View
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}