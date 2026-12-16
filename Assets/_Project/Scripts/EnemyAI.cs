using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public class EnemyAI : MonoBehaviour
{
    public enum EnemyPoolState
    {
        InPool,
        InUse
    }

    public EnemyPoolState poolState;

    private NavMeshAgent agent;
    private Transform player;

    [SerializeField] private float detectionRange = 20f;
    [SerializeField] private float attackRange = 8f;
    [SerializeField] private float rotationSpeed = 90f;
    private float distanceToPlayer;

    [SerializeField] private Weapon currentWeapon;
    private float angleToPlayer;

    private GameManager gameManager;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
        gameManager = GameObject.Find("Game Manager")?.GetComponent<GameManager>();

        agent.updateRotation = false; // Disable automatic rotation by NavMeshAgent
    }

    // Update is called once per frame
    void Update()
    {
        if (!CheckPlayerNotNull())
        {
            agent.isStopped = true;
            return;
        }

        if (gameManager != null && gameManager.isGameOver)
        {
            agent.isStopped = true;
            return;
        }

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

            if (currentWeapon != null && angleToPlayer <= 10 && gameManager != null && !gameManager.isGameOver)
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

    private bool CheckPlayerNotNull()
    {
        if (player == null)
        {
            if (gameManager != null)
            {
                gameManager.isGameOver = true;
            }

            return false;
        }

        bool playerIsActive = player.gameObject.activeInHierarchy;

        if (!playerIsActive)
        {
            if (gameManager != null)
            {
                gameManager.isGameOver = true;
            }

            return false;
        }

        return true;
    }
}
