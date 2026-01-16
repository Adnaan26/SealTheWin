using System;
using System.Collections;
using UnityEngine;

public class TrackCheckpoints : MonoBehaviour
{
    private CheckPointsStack<CheckpointSingle> checkpointSingleStack;
    [SerializeField] private GameObject GameUI;
    [SerializeField] private GameObject WrongCheckPoint;
    [SerializeField] private Material PassedCheckpoint;
    [SerializeField] private Material NextCheckpoint;

    public CheckpointSingle CurrentCheckpoint;
    public Timer timer;
    public GameObject WinScreen;
    
    private SFXManager sfxManager; // Reference to the SFXManager to play sound effects

    private void Awake()
    {
        sfxManager = FindFirstObjectByType<SFXManager>();// new code 
        
        Transform checkpointsTransform = transform.Find("Checkpoints"); // Find the child object named "Checkpoints"

        if (checkpointsTransform == null)
        {
            return; // If the child object is not found, exit the method
        }

        checkpointSingleStack = new CheckPointsStack<CheckpointSingle>();

        for (int i = checkpointsTransform.childCount - 1; i >= 0; i--)
        {
            Transform checkpointSingleTransform = checkpointsTransform.GetChild(i); // Get each child of the "Checkpoints" object
            CheckpointSingle checkpointSingle = checkpointSingleTransform.GetComponent<CheckpointSingle>(); // Get the CheckpointSingle component from the child object

            if (checkpointSingle == null)
            {
                continue;   // If the CheckpointSingle component is not found, skip to the next child
            }

            checkpointSingle.SetTrackCheckpoints(this);
            checkpointSingleStack.Push(checkpointSingle);   // Push the checkpointSingle onto the stack
        }
        CheckCurrentCheckpoint();

        Time.timeScale = 1;
        WrongCheckPoint.SetActive(false);
        WinScreen.SetActive(false);
        GameUI.SetActive(false);
    }

    public void PlayerThroughCheckpoint(CheckpointSingle checkpointSingle)
    {
        if (checkpointSingleStack.Peek() == checkpointSingle)
        {
            Renderer renderer = checkpointSingle.GetComponent<Renderer>();  
            renderer.material = PassedCheckpoint;   // Changes the material of the checkpoint to indicate it has been passed
            checkpointSingleStack.Pop();    // Removes the checkpoint from the stack
                CheckCurrentCheckpoint();   // Checks the current checkpoint
                timer.AddTime();
                StartCoroutine(ShowGameUI());
        }
        else
        {
            StartCoroutine(ShowWrongCheckpointUI());    // Shows the wrong checkpoint UI if the player goes through the wrong checkpoint
        }
    }

    public void CheckCurrentCheckpoint()
    {
       CurrentCheckpoint = checkpointSingleStack.Peek();    // Gets the current checkpoint from the stack
       Renderer Currentrenderer = CurrentCheckpoint.GetComponent<Renderer>();   
       Currentrenderer.material = NextCheckpoint;   // Changes the material of the current checkpoint to indicate it is the next checkpoint
    }

    public void Update()
    {
        if (checkpointSingleStack.Count == 0)
        {
            // Play the win SFX before pausing the game and showing the win screen
            if (WinScreen.activeSelf == false) // Only play once
            {
                sfxManager.PlaySFX("RaceWon");
                WinScreen.SetActive(true);  // Shows the win screen when all checkpoints are passed
                Time.timeScale = 0;
            }
        }
    }

    private IEnumerator ShowGameUI()    //Coroutine to show the Correct checkpoint UI
    {
        GameUI.SetActive(true);
        yield return new WaitForSeconds(3);
        GameUI.SetActive(false);
    }
    
    private IEnumerator ShowWrongCheckpointUI() //Coroutine to show the wrong checkpoint UI
    {
        WrongCheckPoint.SetActive(true);
        yield return new WaitForSeconds(3);
        WrongCheckPoint.SetActive(false);
    }
}
