using UnityEngine;

namespace Prefab
{
    public class Task6_SpawnFallDestroy : MonoBehaviour
    {
        public GameObject coinPrefab;
        int spawnedCount = 8;
        float timer = 0f;

        void Start()
        {
            for (int i = 0; i < spawnedCount; i++)
            {
                float x = Random.Range(-4f, 4f);
                float z = Random.Range(-4f, 4f);
                Instantiate(coinPrefab, new Vector3(x, 6, z), Quaternion.identity);
            }
        }

        void Update()
        {
            timer += Time.deltaTime;

            if (timer >= 1f)
            {
                timer = 0f;
                Task5_CoinFall[] coins = FindObjectsByType<Task5_CoinFall>();
                Debug.Log("Coins on scene: " + coins.Length);
            }
        }
    }
}
