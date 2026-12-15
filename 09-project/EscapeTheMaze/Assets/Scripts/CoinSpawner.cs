using UnityEngine;

public class CoinSpawner : MonoBehaviour
{
    public GameObject coinPrefab;

    private Vector3[] coinPositions =
    {
        new Vector3(10f, 0.5f, 2f),
        new Vector3(14f, 0.5f, 6f),
        new Vector3(2f, 0.5f, 14f),
        new Vector3(16f, 0.5f, 18f),
        new Vector3(22f, 0.5f, 4f)
    };

    void Start()
    {
        foreach (Vector3 position in coinPositions)
        {
            Instantiate(
                coinPrefab,
                position,
                coinPrefab.transform.rotation
            );
        }
    }
}