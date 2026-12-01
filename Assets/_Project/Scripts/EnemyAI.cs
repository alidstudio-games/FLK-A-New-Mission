using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyAI : MonoBehaviour
{
    private NavMeshAgent agent;
    private Transform player;

    [SerializeField] private float detectionRange = 20f;
    [SerializeField] private float rotationSpeed = 90f;
    private float distanceToPlayer;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
    }

    // Update is called once per frame
    void Update()
    {
        if (player == null) return;

        distanceToPlayer = Vector3.Distance(transform.position, player.position);

        ManageEnemyAIMovement();
        ManageEnemyAIRotation();
    }

    private void ManageEnemyAIMovement()
    {
        if (distanceToPlayer <= detectionRange)
        {
            agent.SetDestination(player.position);
            agent.isStopped = false;
        }
        else
        {
            agent.isStopped = true;
        }
    }

    private void ManageEnemyAIRotation()
    {
        if(distanceToPlayer > detectionRange) return;

        Vector3 direction = (player.position - transform.position).normalized;

        if (direction.sqrMagnitude < 0.001f)
        {
            return;
        }

        direction.y = 0f; // Keep the rotation on the horizontal plane

        Quaternion playerRotation = Quaternion.LookRotation(direction);
        float degreesDelta = rotationSpeed * Time.deltaTime; // Adjust rotation speed as needed
        transform.rotation = Quaternion.RotateTowards(transform.rotation, playerRotation, degreesDelta);
    }
}
