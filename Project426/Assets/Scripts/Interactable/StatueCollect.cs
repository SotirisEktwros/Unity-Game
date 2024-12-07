using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StatueCollect : Interactable
{
    public GameObject particle;

    public static int collectedCount = 0;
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
        Debug.Log("Congrats! You collected all 3 Golden Dragon Statues!");

        // Optionally, load a new scene or activate a UI element
        // Uncomment the following lines if using a UI canvas:
        /*
        GameObject congratsScreen = GameObject.Find("CongratsScreen");
        if (congratsScreen != null)
        {
            congratsScreen.SetActive(true);
        }
        */

        // Optionally, stop time
        Time.timeScale = 0;

        // Optionally, load a new scene
        // SceneManager.LoadScene("CongratulationsScene");
    }
}
