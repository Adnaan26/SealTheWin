using System;
using UnityEngine;
using UnityEngine.SceneManagement;
public class MainMenu : MonoBehaviour
{
    private SFXManager sfxManager;
    
     public void Start()
        {
            sfxManager = FindFirstObjectByType<SFXManager>();
        }
     
    public void LoadScene(int sceneIndex)
    {
        Debug.Log("button clicked");
        sfxManager.PlaySFX("mouseClick");
        Time.timeScale = 1;
        SceneManager.LoadScene(sceneIndex);
    }

    public void QuitGame()
    {
        Application.Quit();
    }

   
}
