using UnityEngine;

namespace Prefab
{
    public class Task3_FallingCoins : MonoBehaviour
    {
        public GameObject coinPrefab;

        void Start()
        {
            for (int i = 0; i < 5; i++)
            {
                Instantiate(coinPrefab, new Vector3(i * 2, 5, 0), Quaternion.identity);
            }
        }
    }
}
