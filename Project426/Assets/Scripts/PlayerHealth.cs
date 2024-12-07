using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEditor;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class PlayerHealth : MonoBehaviour
{
    private float health;
    private float lerpTimer;
    [Header("Health Bar")]
    public float maxHealth=100;
    public float chipSpeed = 2f;
    public Image frontHealthBar;
    public Image BackHealthBar;
    [Header("Damage Overlay")]
    public Image overlay;
    public float duration; // how long overlay stays opaque
    public float fadeSpeed; // how quickly image fades

    private float durationTimer;

    // Reference to the fire particle
    private ParticleSystem fireEffect;
    private bool isDead = false;
    public GameObject congratsScreen;

    // Start is called before the first frame update
    void Start()
    {
        health = maxHealth;
        // clear image at the start of the game
        overlay.color = new Color(overlay.color.r, overlay.color.g, overlay.color.b, 0);

        // Find the fire effect
        fireEffect = GetComponentInChildren<ParticleSystem>();
        if (congratsScreen != null)
        {
            congratsScreen.SetActive(false); // hide screen until game ends
        }
    }

    // Update is called once per frame
    void Update()
    {
        health = Mathf.Clamp(health, 0, maxHealth);
        UpdateHealthUI();

        if (health <= 0 && !isDead)
        {
            HandlePlayerDeath();
        }

        if (fireEffect == null || !fireEffect.isPlaying)
        {
            if (overlay.color.a > 0)
            {
                if (health < 30)
                {
                    return;
                }
                durationTimer += Time.deltaTime;
                if (durationTimer > duration)
                {
                    // Fade image
                    float tempAlpha = overlay.color.a;
                    tempAlpha -= Time.deltaTime * fadeSpeed;
                    overlay.color = new Color(overlay.color.r, overlay.color.g, overlay.color.b, tempAlpha);
                }
            }
        }
    }

    public void UpdateHealthUI()
    {
        float fillF = frontHealthBar.fillAmount;
        float fillB = BackHealthBar.fillAmount;
        float hFraction = health / maxHealth;
        if (fillB > hFraction)
        {
            frontHealthBar.fillAmount = hFraction;
            BackHealthBar.color = Color.red;
            lerpTimer += Time.deltaTime;
            float percentComplete = lerpTimer / chipSpeed;
            percentComplete = percentComplete * percentComplete;
            BackHealthBar.fillAmount = Mathf.Lerp(fillB,hFraction,percentComplete);
        }
        if (fillF < hFraction)
        {
            BackHealthBar.fillAmount = hFraction;
            BackHealthBar.color = Color.green;
            lerpTimer += Time.deltaTime;
            float percentComplete = lerpTimer / chipSpeed;
            percentComplete = percentComplete * percentComplete;
            frontHealthBar.fillAmount=Mathf.Lerp(fillF,BackHealthBar.fillAmount,percentComplete);   
        }


       
    }

    public void TakeDamage(float damage)
    {
        health -= damage;
        lerpTimer = 0f;
        durationTimer = 0;

        // Only show the damage overlay if the fire effect is not active
        if (fireEffect == null || !fireEffect.isPlaying)
        {
            overlay.color = new Color(overlay.color.r, overlay.color.g, overlay.color.b, 1);
        }
    }

    public void RestoreHealth(float healAmount)
    {
        health += healAmount;
        lerpTimer = 0f;
    }


    public void HandlePlayerDeath()
    {
        isDead = true;

        // Stop the player's movement
        // Assuming the player has a movement script, disable it
        var movement = GetComponent<InputManager>(); // Replace with your actual movement script
        if (movement != null)
        {
            movement.enabled = false;
        }

        // Optionally, you can stop animations
        var animator = GetComponent<Animator>();
        if (animator != null)
        {
            animator.SetTrigger("Die"); // Use an "Die" animation trigger if you have one
        }

        // You can also stop any other gameplay logic here
        Debug.Log("Player is dead!");

        //TerminateGame();
        EndGame();
    }


    private void EndGame()
    {
        // "Congratulations" screen
        Debug.Log("Congrats! You collected all 3 Golden Dragon Statues!");
        if (congratsScreen != null)
        {
            congratsScreen.SetActive(true);
        }
        Time.timeScale = 0;

        // Show cursor
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        
    }
    public void restart()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

    }
    void TerminateGame()
    {
#if UNITY_EDITOR
        // Stop the game in the editor
        EditorApplication.isPlaying = false;
#else
        // Quit the application
        Application.Quit();
#endif
    }

}
