using UnityEngine;
using System.Collections;
using System.Collections.Generic;


public class FishSpawner : MonoBehaviour
{
    public static FishSpawner Instance;
    private GameObject[] fishPrefabs;
    private List<int> fishNums = new List<int>();
    private List<FishData> fishDatas = new List<FishData>();
    [SerializeField] private Camera gameCamera;

    public float spawnTime = 2f;

    void Awake()
    {
        Instance = this;
    }   
    void Start()
    {
        if (gameCamera == null)
        {
            gameCamera = Camera.main;
        }
        fishPrefabs = Resources.LoadAll<GameObject>("Prefabs");

        foreach (GameObject fish in fishPrefabs)
        {
            if (fish != null)
            {
                fishDatas.Add(null);
                fishNums.Add(0);
            }
        }

        foreach (GameObject fish in fishPrefabs)
        {
            if (fish != null)
            {
                var fishData = fish.GetComponent<FishData>();
                if (fishData != null)
                {
                    fishNums[fishData.fishId] = 0;
                    fishDatas[fishData.fishId] = fishData;
                    int attempts = 0;
                    while (fishNums[fishData.fishId] < fishData.spawnerMax && attempts < fishData.spawnerMax * 20)
                    {
                        attempts++;
                        if (SpawnFish(fish, fishData)) {
                        fishNums[fishData.fishId]++;
                        }
                    }
                }
            }
        }
        StartCoroutine(SpawnLoop());
    }

    IEnumerator SpawnLoop()
    {
        while (true)
        {
            yield return new WaitForSeconds(spawnTime);
            for (int i = 0; i < fishDatas.Count; i++)
            {
                if (fishDatas[i] == null) continue;
                
                if (fishNums[i] < fishDatas[i].spawnerMax && Random.Range(0f, 100f) < fishDatas[i].spawnerProb)
                    {
                        if(SpawnFish(fishDatas[i].gameObject, fishDatas[i])) {
                            fishNums[i] ++;
                        }
                    }
             }
        }
    }

    bool SpawnFish(GameObject Fish, FishData fishData)
    {
        var spawnX = Random.Range(fishData.normalLeftBound, fishData.normalRightBound);
        var spawnY = Random.Range(fishData.normalMinDepth, fishData.normalMaxDepth);
        if (gameCamera != null)
        {
            var cameraX = gameCamera.transform.position.x;
            var cameraY = gameCamera.transform.position.y;
            var cameraWidth = gameCamera.orthographicSize * gameCamera.aspect;
            var cameraHeight = gameCamera.orthographicSize;

            if (!(spawnX > cameraX - cameraWidth && spawnX < cameraX + cameraWidth &&
                -spawnY > cameraY - cameraHeight && -spawnY < cameraY + cameraHeight))
            {
                        Instantiate(Fish, new Vector3(spawnX, -spawnY, 0f), Quaternion.identity);
                        return true;
            }
            else
            {
                return false;
            }
        }
        return false;
    }

    public void FishRemoved(int fishId)
    {
        if (fishId >= 0 && fishId < fishNums.Count)
        {
            fishNums[fishId]--;
            if (fishNums[fishId] < 0)
            {
                fishNums[fishId] = 0;
            }
        }
    }
}
