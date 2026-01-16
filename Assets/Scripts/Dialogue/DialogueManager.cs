using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class DialogueManager : MonoBehaviour
{

    public TextMeshProUGUI nameText;
    
    public TextMeshProUGUI dialogueText;

    public Button nextButton;

    public DialogueSequence Ds;

    public Image characterPortrait;
    
    private IQueue<AdvancedDialogueSO> myQueue = new QueueArray<AdvancedDialogueSO>();
    
    private SFXManager sfxManager; // ref for click noise 

    private string currentScene;
    
    void Start()
    {
        sfxManager = FindFirstObjectByType<SFXManager>();
        StartDialogue();
        currentScene = SceneManager.GetActiveScene().name;
    }
    

    public void StartDialogue()
    {
        foreach (var sentence in Ds.dialogueLines)  // Loops through the dialogue lines in the sequence
        {
            myQueue.Enqueue(sentence);  
        }

        DisplayNextSentence();
    }

    public void DisplayNextSentence()
    {
        sfxManager.PlaySFX("mouseClick");
        if (myQueue.IsEmpty())  //Ends the dialogue if the queue is empty
        {
            EndDialogue();
            return;
        }

        AdvancedDialogueSO sentence = myQueue.Dequeue();
        dialogueText.text = sentence.dialogue;
        characterPortrait.sprite = sentence.Aso.actorPortrait;
        nameText.text = sentence.Aso.actorName;

    }

    void EndDialogue()
    {
        //SceneManager.LoadScene("CheckpointRace");   // Loads the next scene when the dialogue ends
        switch (currentScene)
        {
            case "CheckpointRaceDialogue" :
                SceneManager.LoadScene("CheckpointRace");
                break;
            case "BeginnerRaceDialogue" :
                SceneManager.LoadScene("BeginnerRace");
                break;
            case "AdvancedRaceDialogue" :
                SceneManager.LoadScene("AdvancedRace");
                break;
            default : break;
        }
    }

}
  public enum DialogueActors    //Enum for the characters in the dialogue
    {
        DashFlurry,
        PennardGlidewell
    };