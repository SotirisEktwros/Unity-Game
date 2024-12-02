using UnityEngine;

public class LavaDamage : MonoBehaviour
{
    public float damagePerSecond = 10f; // Damage dealt per second

    private void OnTriggerStay(Collider other)
    {
        // Check if the object has a "Player" tag
        if (other.CompareTag("Player"))
        {
            // Get the player's health script
            PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                // Apply damage
                playerHealth.TakeDamage(damagePerSecond * Time.deltaTime);
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerMotor playerMovement = other.GetComponent<PlayerMotor>();
            if (playerMovement != null)
            {
                playerMovement.AdjustSpeed(0.5f); // Reduce speed by 50%
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerMotor playerMovement = other.GetComponent<PlayerMotor>();
            if (playerMovement != null)
            {
                playerMovement.AdjustSpeed(2f); // Restore speed (inverse of reduction)
            }
        }
    }

}
