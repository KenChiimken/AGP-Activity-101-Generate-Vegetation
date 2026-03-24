using UnityEngine;

public class TreeGenerator : MonoBehaviour
{
    [Header("Tree Settings")]
    public GameObject[] treePrefabs;
    public int numberOfTrees = 15;
    public float minDistanceBetweenTrees = 5f;

    [Header("Spawn Area")]
    public float spawnRadius = 100f;
    public float raycastHeight = 100f;

    [Header("Layers")]
    public LayerMask groundLayer;
    public LayerMask waterLayer;

    void Start()
    {
        GenerateTrees();
    }

    void GenerateTrees()
    {
        int treesSpawned = 0;
        int attempts = 0;

        while (treesSpawned < numberOfTrees && attempts < 300)
        {
            attempts++;

            Vector3 randomPos = transform.position + new Vector3(
                Random.Range(-spawnRadius, spawnRadius),
                raycastHeight,
                Random.Range(-spawnRadius, spawnRadius)
            );

            RaycastHit hit;

            if (Physics.Raycast(randomPos, Vector3.down, out hit, 500f, groundLayer))
            {
                Vector3 spawnPoint = hit.point;

                if (Physics.CheckSphere(spawnPoint, 1f, waterLayer))
                    continue;

                Collider[] nearby = Physics.OverlapSphere(spawnPoint, minDistanceBetweenTrees);
                bool tooClose = false;

                foreach (Collider col in nearby)
                {
                    if (col.CompareTag("Tree"))
                    {
                        tooClose = true;
                        break;
                    }
                }

                if (tooClose)
                    continue;

                GameObject selectedTree = treePrefabs[Random.Range(0, treePrefabs.Length)];

                Quaternion prefabRotation = selectedTree.transform.rotation;

                spawnPoint.y += 0.1f;

                GameObject tree = Instantiate(selectedTree, spawnPoint, prefabRotation);
                tree.tag = "Tree";

                treesSpawned++;
            }
        }

        Debug.Log("Trees Spawned: " + treesSpawned);
    }
}
