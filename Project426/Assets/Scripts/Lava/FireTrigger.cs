using UnityEngine;

public class FireTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        // Check if the object entering the trigger is the Player
        if (other.CompareTag("Player"))
        {
            // Get the particle attached to the player
            ParticleSystem fireEffect = other.GetComponentInChildren<ParticleSystem>();
            if (fireEffect != null)
            {
                // Play the fire effect
                fireEffect.Play();

                // Play the fire sound effect
                AudioSource fireSound = fireEffect.GetComponent<AudioSource>();
                if (fireSound != null)
                {
                    fireSound.Play();
                }
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        // Check if the object leaving the trigger is the Player
        if (other.CompareTag("Player"))
        {
            // Get the particle attached to the player
            ParticleSystem fireEffect = other.GetComponentInChildren<ParticleSystem>();
            if (fireEffect != null)
            {
                // Stop the fire effect
                fireEffect.Stop();

                // Stop the sound
                AudioSource fireSound = fireEffect.GetComponent<AudioSource>();
                if (fireSound != null)
                {
                    fireSound.Stop();
                }
            }
        }
    }
}
