using UnityEngine;
using UnityEngine.SceneManagement;

public class ScoreManager : MonoBehaviour
{
    private int totalcoin; // Stores the player's total coins

    // Called once at game start
    // Loads saved total coins from PlayerPrefs (default 1000 if not found)
    void Start()
    {
        totalcoin = PlayerPrefs.GetInt("TotalCoins", 1000);
    }

    // Returns the player's total coins
    public int getTotalCoin()
    {
        return totalcoin;
    }

    // Adds coins to total and saves the updated value in PlayerPrefs
    public void setTotalCoin(int value)
    {
        totalcoin += value;
        PlayerPrefs.SetInt("TotalCoins", totalcoin);
    }
}
