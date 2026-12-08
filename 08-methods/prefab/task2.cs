using UnityEngine;

namespace Prefab
{
    public class Task2_SpawnRandom : MonoBehaviour
    {
        public GameObject coinPrefab;
        int count = 10;

        void Start()
        {
            for (int i = 0; i < count; i++)
            {
                float x = Random.Range(-5f, 5f);
                float z = Random.Range(-5f, 5f);
                Instantiate(coinPrefab, new Vector3(x, 1, z), Quaternion.identity);
            }

            Debug.Log("Spawned: " + count);
        }
    }
}
