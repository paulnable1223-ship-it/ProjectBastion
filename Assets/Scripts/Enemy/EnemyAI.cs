using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    public Transform core;
    public Transform player;
    public float detectionRange = 8f;
    public float attackRange = 2f;
    public float attackDamage = 10f;
    public float attackCooldown = 1f;
    public float playerAttackRange = 2f;
    public float playerAttackDamage = 10f;
    public float playerAttackCooldown = 1f;

    private float nextPlayerAttackTime;
    private Health playerHealth;
    private float nextAttackTime;
    private Health coreHealth;


    private NavMeshAgent agent;

    void Start()
    {
        playerHealth = player.GetComponent<Health>();
        coreHealth = core.GetComponent<Health>();
        agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        if (player == null || core == null)
            return;

        float playerDistance = Vector3.Distance(transform.position, player.position);

        // Player is close
        if (playerDistance <= detectionRange)
        {
            if (playerDistance > playerAttackRange)
            {
                agent.SetDestination(player.position);
            }
            else
            {
                agent.ResetPath();

                if (Time.time >= nextPlayerAttackTime)
                {
                    playerHealth.TakeDamage(playerAttackDamage);
                    Debug.Log("Player Hit!");

                    nextPlayerAttackTime = Time.time + playerAttackCooldown;
                }
            }
        }
        else
        {
            float coreDistance = Vector3.Distance(transform.position, core.position);

            if (coreDistance > attackRange)
            {
                agent.SetDestination(core.position);
            }
            else
            {
                agent.ResetPath();

                if (Time.time >= nextAttackTime)
                {
                    coreHealth.TakeDamage(attackDamage);
                    nextAttackTime = Time.time + attackCooldown;
                }
            }
        }
    }
}