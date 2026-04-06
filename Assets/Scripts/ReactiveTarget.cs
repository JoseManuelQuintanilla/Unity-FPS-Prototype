using UnityEngine;
using UnityEngine.AI;
using System.Collections;

public class ReactiveTarget : MonoBehaviour, IReactiveTarget
{
    [SerializeField] private AudioClip enemyHit;
    [SerializeField] private AudioClip enemyDeath;

    private bool dead = false;

    private AudioSource audioSource;
    private NavMeshAgent navMeshAgent;
    private Collider enemyCollider;
    private WanderingAI wanderingAI;
    private MoveByNavMeshAgent moveByNavMeshAgent;

    private void Start()
    {
        audioSource = GetComponent<AudioSource>();
        navMeshAgent = GetComponent<NavMeshAgent>();
        enemyCollider = GetComponent<Collider>();
        wanderingAI = GetComponent<WanderingAI>();
        moveByNavMeshAgent = GetComponent<MoveByNavMeshAgent>();
    }

    public void ReactToHit()
    {
        if (dead) return;

        dead = true;

        // Stop all movement immediately
        if (wanderingAI != null)
        {
            wanderingAI.SetAlive(false);
        }

        if (moveByNavMeshAgent != null)
        {
            moveByNavMeshAgent.enabled = false;
        }

        if (navMeshAgent != null)
        {
            navMeshAgent.isStopped = true;
            navMeshAgent.enabled = false;
        }

        // Prevent further hits / weird physics interactions
        if (enemyCollider != null)
        {
            enemyCollider.enabled = false;
        }

        // Optional immediate hit sound
        if (enemyHit != null)
        {
            AudioSource.PlayClipAtPoint(enemyHit, transform.position);
        }

        StartCoroutine(DieRoutine());
    }

    private IEnumerator DieRoutine()
    {
        // Small pause so hit sound feels separate
        yield return new WaitForSeconds(0.05f);

        // Death sound
        if (enemyDeath != null)
        {
            AudioSource.PlayClipAtPoint(enemyDeath, transform.position);
        }

        // Simple fall-over animation
        float rotated = 0f;
        while (rotated < 90f)
        {
            float step = 180f * Time.deltaTime;
            transform.Rotate(-step, 0f, 0f, Space.Self);
            rotated += step;
            yield return null;
        }

        // Stay on ground briefly before disappearing
        yield return new WaitForSeconds(1.2f);

        Destroy(gameObject);
    }
}

public interface IReactiveTarget
{
    void ReactToHit();
}