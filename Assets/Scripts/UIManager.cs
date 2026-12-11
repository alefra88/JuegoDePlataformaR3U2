using TMPro;
using UnityEngine;

public class UIManager : MonoBehaviour
{
    public TMP_Text coinText;
    private int totalCoins = 0;
    private int collectedCoins = 0;

    void UpdateCoinText()
    {
        coinText.text = $"{collectedCoins} / {totalCoins}";
    }
    private void Start()
    {
        GameObject[] coins = GameObject.FindGameObjectsWithTag("Coin");
        totalCoins= coins.Length;
        UpdateCoinText();
    }
    public void CoinCollected()
    {
        collectedCoins++;
        if (collectedCoins == totalCoins)
        {
            LoadNextLevel();
        }
        UpdateCoinText() ;
    }
    void LoadNextLevel()
    {
        return;
    }
}