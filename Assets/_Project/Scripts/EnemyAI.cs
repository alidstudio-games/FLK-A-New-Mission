using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyAI : MonoBehaviour
{
    private NavMeshAgent agent;
    private Transform player;

    [SerializeField] private float detectionRange = 20f;
    [SerializeField] private float attackRange = 8f;
    [SerializeField] private float rotationSpeed = 90f;
    private float distanceToPlayer;

    [SerializeField] private Weapon currentWeapon;
    private float angleToPlayer;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        player = GameObject.FindGameObjectWithTag("Player")?.transform;

        agent.updateRotation = false; // Disable automatic rotation by NavMeshAgent
    }

    // Update is called once per frame
    void Update()
    {
        if (player == null) return;

        distanceToPlayer = Vector3.Distance(transform.position, player.position);

        ManageEnemyAIRotation();
        ManageEnemyAIMovement();
    }

    private void ManageEnemyAIMovement()
    {
        if (distanceToPlayer <= detectionRange && distanceToPlayer > attackRange)
        {
            agent.SetDestination(player.position);
            agent.isStopped = false;
        }
        else if (distanceToPlayer <= attackRange)
        {
            agent.isStopped = true;

            if (currentWeapon != null && angleToPlayer <= 10) // Only shoot if player is within firing angle
            {
                currentWeapon.Shoot();
            }
        }
        else
        {
            agent.isStopped = true;
        }
    }

    private void ManageEnemyAIRotation()
    {
        if(distanceToPlayer > detectionRange) return;

        Vector3 direction = player.position - transform.position;

        direction.y = 0f;

        angleToPlayer = Vector3.Angle(transform.forward, direction);

        if (direction.sqrMagnitude < 0.001f) return;

        direction.Normalize();

        Quaternion playerRotation = Quaternion.LookRotation(direction);
        float degreesDelta = rotationSpeed * Time.deltaTime; // Adjust rotation speed as needed
        transform.rotation = Quaternion.RotateTowards(transform.rotation, playerRotation, degreesDelta);
    }
}
