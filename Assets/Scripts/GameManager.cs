using UnityEngine;
using UnityEngine.SceneManagement;

// GameManager: the "brain" of each level.
// - Counts the coins collected in this level and the total score.
// - Decides if the exit is unlocked (enough coins).
// - Restarts the level when the player dies.
// - Loads the next level, or shows the congratulations screen on the last level.
// There is ONE GameManager in each scene (put it on an empty object called "GameManager").
public class GameManager : MonoBehaviour
{
    // "static" means it belongs to the class, not to one object.
    // Instance lets any script write GameManager.Instance.AddCoin() without searching for it.
    public static GameManager Instance;

    // Static variables survive when a new scene is loaded,
    // so we use this to carry the score from Level 1 to Level 2.
    public static int coinsFromPreviousLevels = 0;

    [Header("Level settings")]
    public bool isFirstLevel = true; // tick on Level 1, untick on Level 2
    public int coinsToUnlockExit = 5;  // coins needed before the switch works
    public string nextLevelName = "Level2"; // leave EMPTY on the last level
    public float restartDelay = 1.5f; // seconds to wait before restarting after death

    // "{ get; private set; }" = other scripts can READ it but only this script can CHANGE it.
    public int CoinsThisLevel { get; private set; }

    // "=>" makes a read-only property that is calculated every time you ask for it.
    public int TotalScore => coinsFromPreviousLevels + CoinsThisLevel;
    public bool ExitUnlocked => CoinsThisLevel >= coinsToUnlockExit;
    public int CoinsMissing => Mathf.Max(coinsToUnlockExit - CoinsThisLevel, 0);

    bool levelOver; // stops death/win from being triggered twice

    void Awake()
    {
        Instance = this; // this exact GameManager object; stores this GameManager in it, so any other script can reach it by writing GameManager.Instance, without searching the scene
        Time.timeScale = 1f; // un-pause, in case the game was paused on the win screen

        // Starting the game from Level 1 always starts with a score of 0.
        if (isFirstLevel) coinsFromPreviousLevels = 0;
    }

    // Called by Coin.cs when the player picks up a coin.
    public void AddCoin()
    {
        CoinsThisLevel++;

        if (CoinsThisLevel == coinsToUnlockExit)
            UIManager.Instance.ShowMessage("Enough coins! Find the switch to open the exit.", 3f); // for 3 seconds
    }

    // Called by Health.cs when the player's HP reaches 0 (enemy shots or falling).
    public void PlayerDied()
    {
        if (levelOver) return;
        levelOver = true;

        UIManager.Instance.ShowMessage("You died!", restartDelay);
        // Invoke calls a method after a delay (in seconds).
        Invoke(nameof(RestartLevel), restartDelay);
    }

    void RestartLevel()
    {
        // Reload the scene we are in right now. Everything goes back to the start,
        // and the coins collected in THIS level are lost (coinsFromPreviousLevels is kept).
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    // Called by LevelGoal.cs when the player reaches the goal.
    public void LevelComplete()
    {
        if (levelOver) return;
        levelOver = true;

        if (string.IsNullOrEmpty(nextLevelName))
        {
            // Last level: show the congratulations message with the score and pause the game.
            UIManager.Instance.ShowEndScreen("Congratulations!\nYou finished the game!\n\nScore: " + TotalScore + " coins");
            Time.timeScale = 0f; // freezes everything that uses Time.deltaTime
        }
        else
        {
            // Save this level's coins into the static variable, then load the next level.
            coinsFromPreviousLevels += CoinsThisLevel;
            SceneManager.LoadScene(nextLevelName);
        }
    }

    // Hook this to a "Play again" button on the end screen (optional).
    public void RestartGame()
    {
        SceneManager.LoadScene(0); // scene 0 in Build Settings = Level 1
    }
}
