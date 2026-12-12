using UnityEngine;

namespace Objects
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance;
        public event System.Action<int> OnScoreChanged;
        int score = 0;

        void Awake()
        {
            Instance = this;
        }

        public void AddScore(int v)
        {
            score += v;
            OnScoreChanged?.Invoke(score);
        }
    }

    public class Task3_BonusTrigger : MonoBehaviour
    {
        void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                GameManager.Instance.AddScore(1);
                Destroy(gameObject);
            }
        }
    }

    public class Task3_HUD : MonoBehaviour
    {
        private GameManager manager;
        private int currentScore = 0;

        void Start()
        {
            manager = GameManager.Instance;
            manager.OnScoreChanged += UpdateScore;
            UpdateScore(0);
        }

        void OnDestroy()
        {
            if (manager != null)
            {
                manager.OnScoreChanged -= UpdateScore;
            }
        }

        void UpdateScore(int score)
        {
            currentScore = score;
            Debug.Log("Score: " + score);
        }

        void OnGUI()
        {
            GUI.Label(new Rect(20, 20, 200, 50),
                "Score: " + currentScore);
        }
    }
}
