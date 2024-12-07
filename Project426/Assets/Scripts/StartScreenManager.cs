using UnityEngine;
using UnityEngine.SceneManagement;

public class StartScreenManager : MonoBehaviour
{
    public GameObject startScreenUI; 

    private void Start()
    {
        Time.timeScale = 0;
        if (startScreenUI != null)
        {
            startScreenUI.SetActive(true);
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Return))
        {
            StartGame();
        }
    }

    public void StartGame()
    {
        Time.timeScale = 1;
        if (startScreenUI != null)
        {
            startScreenUI.SetActive(false);
        }
    }

}
