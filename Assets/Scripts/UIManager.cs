using TMPro;          // TextMeshPro text
using UnityEngine;
using UnityEngine.UI; // Slider

// UIManager: updates the screen UI every frame:
//   - the player's HP (bar + text)
//   - coins collected / coins needed, and the total score
//   - short messages ("You died!", "Collect 3 more coins", ...)
//   - the end screen with the congratulations message
// (The enemies' HP bars are handled by EnemyHealthBar.cs, one per enemy.)
public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [Header("HUD")]
    public Slider playerHealthBar;
    public TMP_Text healthText;
    public TMP_Text coinsText;
    public TMP_Text scoreText;   // top-right corner: the total score
    public TMP_Text messageText;

    [Header("End screen")]
    public GameObject endPanel; // a panel that is hidden until the game is won
    public TMP_Text endText;

    Health playerHealth;
    float messageHideTime;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        playerHealth = GameObject.FindGameObjectWithTag("Player").GetComponent<Health>();
        playerHealthBar.maxValue = playerHealth.maxHealth;
        endPanel.SetActive(false);
        messageText.text = "";
    }

    void Update()
    {
        // Player HP
        playerHealthBar.value = playerHealth.CurrentHealth;
        healthText.text = "HP: " + playerHealth.CurrentHealth + " / " + playerHealth.maxHealth;

        // Coins and score
        GameManager gm = GameManager.Instance;
        coinsText.text = "Coins: " + gm.CoinsThisLevel + " / " + gm.coinsToUnlockExit;
        if (scoreText != null) scoreText.text = "Score: " + gm.TotalScore;

        // Hide the message when its time is up.
        // unscaledTime keeps counting even when the game is paused (Time.timeScale = 0).
        if (messageText.text != "" && Time.unscaledTime > messageHideTime)
            messageText.text = "";
    }

    public void ShowMessage(string message, float duration)
    {
        messageText.text = message;
        messageHideTime = Time.unscaledTime + duration;
    }

    public void ShowEndScreen(string message)
    {
        endPanel.SetActive(true);
        endText.text = message;
    }
}
