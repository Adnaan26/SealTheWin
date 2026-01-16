using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

public class Timer : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI TimerText;
    public float currentTime;
    public float startTime = 20;

    public bool isPlayed;

    private SFXManager sfxManager; // Reference to the SFXManager to play sound effects

    [SerializeField] private GameObject LoseScreen;

    void Start()
    {
        sfxManager = FindFirstObjectByType<SFXManager>();// new code 
        Time.timeScale = 1; // Resets the game time to normal when the game starts
        LoseScreen.SetActive(false);    // Hides the lose screen at the start of the game
        currentTime = startTime;    // Sets the current time to the start time
    }

    void Update()
    {
        currentTime -= 1 * Time.deltaTime;

        int minutes = Mathf.FloorToInt(currentTime / 60);   // Calculates the minutes from the current time
        int seconds = Mathf.FloorToInt(currentTime % 60);   // Calculates the seconds from the current time

        TimerText.text = string.Format("{0:D2}:{1:D2}", minutes, seconds); // Formats the timer text to show minutes and seconds

        if (currentTime <= 0)
        {
            currentTime = 0;
            LoseScreen.SetActive(true); // Shows the lose screen when the timer reaches 0
            if (!isPlayed)
            {
                sfxManager.PlaySFX("lostTheGame");
                isPlayed = true;
            }

            Time.timeScale = 0; // Pauses the game when the timer reaches 0
        }
    }

    public void AddTime()
    {
        sfxManager.PlaySFX("checkpointReached"); // Plays the sound effect for adding time
        currentTime += 5;   // Adds 5 seconds to the timer when player passes a checkpoint
    }
}
