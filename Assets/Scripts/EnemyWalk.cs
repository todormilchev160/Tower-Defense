using UnityEngine;
using UnityEngine.AI;

public class EnemyWalk : MonoBehaviour
{
    [SerializeField] private string destinationTag = "EnemyDestination";

    [System.Serializable]
    public class WeightedArea
    {
        public string areaName;
        [Min(0f)] public float weight = 1f;
    }

    [Header("NavMesh Areas")]
    [SerializeField] private WeightedArea[] availableAreas =
    {
        new WeightedArea { areaName = "Shortcut1", weight = 50f },
        new WeightedArea { areaName = "Shortcut2", weight = 20f },
        new WeightedArea { areaName = "Shortcut3", weight = 20f },
        new WeightedArea { areaName = "Shortcut4", weight = 10f }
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

        if (Random.value >= areaSelectionChance ||
            availableAreas.Length == 0)
        {
            Debug.Log(gameObject.name + " can only use Walkable");
            return;
        }

        // Calculate the total weight.
        float totalWeight = 0f;

        foreach (WeightedArea area in availableAreas)
        {
            totalWeight += Mathf.Max(0f, area.weight);
        }

        if (totalWeight <= 0f)
            return;

        float randomValue = Random.Range(0f, totalWeight);

        // Select a shortcut based on its weight.
        foreach (WeightedArea area in availableAreas)
        {
            if (area.weight <= 0f)
                continue;

            randomValue -= area.weight;

            if (randomValue <= 0f)
            {
                int areaIndex = NavMesh.GetAreaFromName(area.areaName);

                if (areaIndex == -1)
                {
                    Debug.LogError("NavMesh area not found: " + area.areaName);
                    return;
                }

                agent.areaMask |= 1 << areaIndex;

                Debug.Log(gameObject.name + " unlocked " + area.areaName);

                return;
            }
        }
    }

    public void ResumeMovement()
    {
        if (destination == null) return;

        agent.isStopped = false;
        agent.SetDestination(destination.position);
    }
}