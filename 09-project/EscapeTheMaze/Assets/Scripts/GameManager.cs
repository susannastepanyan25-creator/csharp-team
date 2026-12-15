using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public int collectedCoins = 0;
    public int totalCoins = 5;

    public TMP_Text coinText;
    public TMP_Text winText;
    public GameObject winPanel;

    private bool gameWon = false;

    void Awake()
    {
        Instance = this;
        Time.timeScale = 1f;
    }

    void Start()
    {
        UpdateCoinText();
        winText.text = "";
        winPanel.SetActive(false);
    }

    public void AddCoin()
    {
        collectedCoins++;
        UpdateCoinText();
    }

    void UpdateCoinText()
    {
        coinText.text = "Coins: " +
            collectedCoins + " / " + totalCoins;
    }

    public void CheckWin()
    {
        if (gameWon)
            return;

        if (collectedCoins >= totalCoins)
        {
            gameWon = true;
            winText.text = "";
            winPanel.SetActive(true);

            Time.timeScale = 0f;

            Debug.Log("You Win!");
        }
        else
        {
            winText.text = "Collect all coins first!";
        }
    }

    public void ClearMessage()
    {
        if (!gameWon)
        {
            winText.text = "";
        }
    }
}