using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public TMP_Text coinText;
    private int totalCoins = 0;
    private int collectedCoins = 0;

    public TMP_Text textTime;
    public float startTime = 15;
    private float leftTime;

    void UpdateCoinText()
    {
        coinText.text = $"{collectedCoins} / {totalCoins}";
    }
    private void Start()
    {
        GameObject[] coins = GameObject.FindGameObjectsWithTag("Coin");
        totalCoins = coins.Length;
        UpdateCoinText();

        leftTime = startTime;
    }

    private void Update()
    {
        if (leftTime <= 0)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
        leftTime -= Time.deltaTime;
        leftTime = Mathf.Max(leftTime, 0f);
        textTime.text = leftTime.ToString("F2");
    }
    public void CoinCollected()
    {
        collectedCoins++;
        if (collectedCoins == totalCoins)
        {
            LoadNextLevel();
        }
        UpdateCoinText();
    }
    void LoadNextLevel()
    {
        int currentIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentIndex + 1);
    }
}