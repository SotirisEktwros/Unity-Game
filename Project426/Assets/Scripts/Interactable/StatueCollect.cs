using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StatueCollect : Interactable
{
    public GameObject particle;
    public GameObject congratsScreen; 

    public static int collectedCount = 0;
    private void Start()
    {
        if (congratsScreen != null)
        {
            congratsScreen.SetActive(false); // hide screen until game ends
        }
    }

    protected override void Interact()
    {
        collectedCount++;
        Debug.Log("Collected Count: " + collectedCount);
        Destroy(gameObject);
        Instantiate(particle, transform.position, Quaternion.identity);
        if (collectedCount == 4)
        {
            EndGame();
        }
    }

    private void EndGame()
    {
        // "Congratulations" screen
        Debug.Log("Congrats! You collected all 4 Golden Dragon Statues!");
        if (congratsScreen != null)
        {
            congratsScreen.SetActive(true);
        }
        Time.timeScale = 0;

        // Show cursor
        Cursor.lockState = CursorLockMode.None; 
        Cursor.visible = true; 
    }
    public void RestartGame()
    {

        if (congratsScreen != null)
        {
            congratsScreen.SetActive(false);
        }
        // Play again
        Time.timeScale = 1;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // Reload scene
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        collectedCount = 0;

    }
}
