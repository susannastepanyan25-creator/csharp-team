using UnityEngine;

public class MovingObstacle : MonoBehaviour
{
    public float speed = 1.5f;
    public float distance = 1.2f;

    private Vector3 startPosition;
    private Rigidbody rb;

    void Start()
    {
        startPosition = transform.position;
        rb = GetComponent<Rigidbody>();
    }

    void FixedUpdate()
    {
        float movement = Mathf.PingPong(
            Time.time * speed, distance
        );

        Vector3 newPosition = startPosition +
            Vector3.right * movement;

        rb.MovePosition(newPosition);
    }
}