using UnityEngine;
using System.Collections;

namespace Objects
{
    public class Task4_Spawner : MonoBehaviour
    {
        public GameObject bonusPrefab;
        private Coroutine spawnRoutine;

        void Start()
        {
            StartCoroutine(StopAfter());
            spawnRoutine = StartCoroutine(SpawnWave());
        }

        IEnumerator SpawnWave()
        {
            while (true)
            {
                Vector3 position = new Vector3(
                    Random.Range(-3f, 3f),
                    0.5f,
                    Random.Range(-3f, 3f)
                );

                Instantiate(bonusPrefab, position,
                    Quaternion.identity);

                yield return new WaitForSeconds(2f);
            }
        }

        IEnumerator StopAfter()
        {
            yield return new WaitForSeconds(10f);

            StopCoroutine(spawnRoutine);
            Debug.Log("Spawning stopped!");
        }
    }
}
