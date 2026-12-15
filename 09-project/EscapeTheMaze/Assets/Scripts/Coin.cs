using UnityEngine;

public class Coin : MonoBehaviour
{
    public float rotationSpeed = 90f;

    private bool collected = false;

    void Update()
    {
        transform.Rotate(
            Vector3.up,
            rotationSpeed * Time.deltaTime,
            Space.World
        );
    }

    void OnTriggerEnter(Collider other)
    {
        if (!collected &&
            other.GetComponent<PlayerMovement>() != null)
        {
            collected = true;

            GameManager.Instance.AddCoin();

            Debug.Log("Coin collected!");

            Destroy(gameObject);
        }
    }
}