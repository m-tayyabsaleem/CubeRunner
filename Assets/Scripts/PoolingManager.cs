using UnityEngine;

public class PoolingManager : MonoBehaviour
{
    [Header("Road Settings")]
    public GameObject roadPrefab;       // Prefab for road
    public GameObject existingRoad;     // Road already in scene
    public int roadCount = 5;           // Total active roads
    public float roadLength = 45f;      // Length of each road piece

    [Header("Player Reference")]
    public Transform player;            // Player transform

    private GameObject[] roads;         // All road objects
    private int startIndex = 0;         // Oldest road index

    // Called once when the game starts
    // Creates road pieces and stores them in the array
    void Start()
    {
        roads = new GameObject[roadCount];
        roads[0] = existingRoad; // First road is the one already placed

        float startZ = existingRoad.transform.position.z;

        // Spawn the rest of the roads ahead of the first one
        for (int i = 1; i < roadCount; i++)
        {
            Vector3 pos = new Vector3(0f, 0f, startZ + i * roadLength);
            roads[i] = Instantiate(roadPrefab, pos, Quaternion.identity);
        }
    }

    // Called every frame
    // Checks if the player passed a middle road, then moves the oldest road ahead
    void Update()
    {
        int middleIndex = (startIndex + 2) % roadCount;
        GameObject middleRoad = roads[middleIndex];

        if (player.position.z > middleRoad.transform.position.z)
        {
            GameObject preRoad = roads[startIndex]; // Oldest road
            int lastIndex = (startIndex + roadCount - 1) % roadCount;
            float newZ = roads[lastIndex].transform.position.z + roadLength;

            // Move old road forward
            preRoad.transform.position = new Vector3(0f, 0f, newZ);

            // Reactivate children (coins, fences, etc.)
            foreach (Transform child in preRoad.transform)
            {
                child.gameObject.SetActive(true);

                // Reactivate nested children if any
                foreach (Transform subChild in child)
                {
                    subChild.gameObject.SetActive(true);
                }
            }

            // Update start index for the next cycle
            startIndex = (startIndex + 1) % roadCount;
        }
    }
}
