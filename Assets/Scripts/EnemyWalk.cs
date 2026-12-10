using UnityEngine;
using UnityEngine.AI;

public class EnemyWalk : MonoBehaviour
{
    [SerializeField] private string destinationTag = "EnemyDestination";

    [Header("NavMesh Areas")]
    [SerializeField]
    private string[] availableAreas =
    {
        "Shortcut1",
        "Shortcut2",
        "Shortcut3",
        "Shortcut4"
    };

    [Range(0f, 1f)]
    [SerializeField] private float areaSelectionChance = 0.5f;

    private NavMeshAgent agent;
    private Transform destination;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();

        SelectRandomArea();

        GameObject destinationObject =
            GameObject.FindGameObjectWithTag(destinationTag);

        if (destinationObject != null)
        {
            destination = destinationObject.transform;
            agent.SetDestination(destination.position);
        }
    }

    void SelectRandomArea()
    {
        int walkableIndex = NavMesh.GetAreaFromName("Walkable");

        // Always allow the default Walkable area.
        agent.areaMask = 1 << walkableIndex;

        // Chance to unlock one additional area.
        if (Random.value < areaSelectionChance && availableAreas.Length > 0)
        {
            int randomIndex = Random.Range(0, availableAreas.Length);

            string selectedArea = availableAreas[randomIndex];

            int areaIndex = NavMesh.GetAreaFromName(selectedArea);

            if (areaIndex == -1)
            {
                Debug.LogError("NavMesh area not found: " + selectedArea);
                return;
            }

            agent.areaMask |= 1 << areaIndex;

            Debug.Log(gameObject.name + " unlocked " + selectedArea);
        }
        else
        {
            Debug.Log(gameObject.name + " can only use Walkable");
        }
    }

    public void ResumeMovement()
    {
        if (destination == null) return;

        agent.isStopped = false;
        agent.SetDestination(destination.position);
    }
}