using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System.Collections;

// Game state types
public enum GameStates
{
    MainMenu,
    Playing,
    Pause,
    GameOver
}

public class UIManager : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject mainMenu;       // Main menu panel
    public GameObject sceneIcon;      // In-game HUD icons
    public GameObject pauseMenu;      // Pause menu panel
    public GameObject gameOverMenu;   // Game over panel

    [Header("UI Texts")]
    public TextMeshProUGUI coinText;       // Current run coin count
    public TextMeshProUGUI totalCoinText;  // Saved total coins
    public TextMeshProUGUI countdownText;  // Countdown before play
    public TextMeshProUGUI distanceText;   // Distance display

    [Header("Game References")]
    public ScoreManager scoreManager;     // Reference to score manager
    public PlayerMovement playerMovement; // Player movement script
    public GameObject player;             // Player object

    [Header("Audio Settings")]
    public AudioSource audioSource;       // Audio source for UI sounds
    public AudioClip respawnClip;         // Clip played on respawn

    public GameStates currentState; // Current game state
    public int collectcoin;         // Coins collected in current run

    // Called when the game starts
    void Start()
    {
        // Start in main menu
        currentState = GameStates.MainMenu;
        mainMenu.SetActive(true);
        pauseMenu.SetActive(false);
        gameOverMenu.SetActive(false);
        sceneIcon.SetActive(false);

        // Show total coins from PlayerPrefs
        int coin = getTotalCoin();
        totalCoinText.text = coin.ToString();
    }

    // Pause the game and show pause menu
    public void OnPausePress()
    {
        currentState = GameStates.Pause;
        pauseMenu.SetActive(true);
        sceneIcon.SetActive(false);
    }

    // Load saved game data and prepare to play
    public void OnLoadGamePress()
    {
        currentState = GameStates.Pause;

        audioSource.PlayOneShot(respawnClip); // Play respawn sound
        startCountdown(); // Start countdown before playing

        mainMenu.SetActive(false);
        gameOverMenu.SetActive(false);
        pauseMenu.SetActive(false);
        sceneIcon.SetActive(true);

        playerMovement.isTurnLeft = false;
        playerMovement.isTurnRight = false;

        // Load collected coins
        collectcoin = PlayerPrefs.GetInt("Collected Coins", 0);

        // Restore player position
        float x = PlayerPrefs.GetFloat("PlayerX", 0f);
        float y = PlayerPrefs.GetFloat("PlayerY", 0f);
        float z = PlayerPrefs.GetFloat("PlayerZ", 0f);
        player.transform.position = new Vector3(x, y, z);
    }

    // Quit the game
    public void OnQuitPress()
    {
        Application.Quit();
    }

    // Resume the game from pause
    public void OnResumePress()
    {
        currentState = GameStates.Pause;
        pauseMenu.SetActive(false);
        sceneIcon.SetActive(true);
        startCountdown();
    }

    // Start a new game run
    public void OnStartPress()
    {
        currentState = GameStates.MainMenu;

        mainMenu.SetActive(false);
        sceneIcon.SetActive(true);
        pauseMenu.SetActive(false);

        // Reset coins for new run
        PlayerPrefs.SetInt("Collected Coins", 0);
        collectcoin = 0;

        startCountdown();
    }

    // Go back to main menu
    public void OnMainMenuPress()
    {
        currentState = GameStates.MainMenu;

        mainMenu.SetActive(true);
        pauseMenu.SetActive(false);
        gameOverMenu.SetActive(false);
        sceneIcon.SetActive(false);

        // Reload scene
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    // Show game over screen and save position
    public void gameOver()
    {
        currentState = GameStates.GameOver;

        mainMenu.SetActive(false);
        pauseMenu.SetActive(false);
        gameOverMenu.SetActive(true);
        sceneIcon.SetActive(false);

        Vector3 pos = player.transform.position;
        PlayerPrefs.SetFloat("PlayerX", pos.x);
        PlayerPrefs.SetFloat("PlayerY", pos.y);
        PlayerPrefs.SetFloat("PlayerZ", pos.z - 5f);
    }

    // Start the countdown coroutine
    public void startCountdown()
    {
        StartCoroutine(CountdownRoutine());
    }

    // Countdown before starting gameplay
    private IEnumerator CountdownRoutine()
    {
        countdownText.gameObject.SetActive(true);

        countdownText.text = "3";
        yield return new WaitForSeconds(1f);

        countdownText.text = "2";
        yield return new WaitForSeconds(1f);

        countdownText.text = "1";
        yield return new WaitForSeconds(1f);

        countdownText.text = "GO!";
        yield return new WaitForSeconds(0.5f);

        countdownText.gameObject.SetActive(false);

        currentState = GameStates.Playing; // Switch to playing
        sceneIcon.SetActive(true);
    }

    // Increase coin count and update UI
    public void displayCoinCount()
    {
        collectcoin += 1;
        PlayerPrefs.SetInt("Collected Coins", collectcoin);
        coinText.text = collectcoin.ToString();
    }

    // Get total saved coins
    public int getTotalCoin()
    {
        return PlayerPrefs.GetInt("TotalCoins");
    }

    // Show distance travelled on UI
    public void showDistance(int distance)
    {
        distanceText.text = distance.ToString() + " m";
    }
}
