using UnityEngine;

namespace Prefab
{
    public class Task5_CoinFall : MonoBehaviour
    {
        void FixedUpdate()
        {
            if (transform.position.y < -2)
            {
                Debug.Log(gameObject.name);
                Destroy(gameObject);
            }
        }
    }
}
