using UnityEngine;

public class LavaEruption : MonoBehaviour
{
    public Transform firePrefab; 
    public float eruptionHeight = 9f;
    public float eruptionSpeed = 5f;
    public float eruptionInterval = 7f;
    public float damagePerSecond = 10f; 

    private float initialHeight;
    private float eruptionTimer;

    void Start()
    {
        Collider eruptionCollider = GetComponent<Collider>();
        Collider playerCollider = GameObject.FindWithTag("Player").GetComponent<Collider>();

        if (firePrefab != null)
        {
            initialHeight = firePrefab.position.y;
        }
        else
        {
            Debug.LogError("Fire prefab is not assigned!");
        }
    }

    void Update()
    {
        if (firePrefab != null)
        {
            eruptionTimer += Time.deltaTime;

            float phase = Mathf.PingPong(eruptionTimer * eruptionSpeed, eruptionInterval);
            float heightOffset = Mathf.Lerp(0, eruptionHeight, phase / eruptionInterval);

            firePrefab.position = new Vector3(
                firePrefab.position.x,
                initialHeight + heightOffset,
                firePrefab.position.z
            );
        }
    }

    // lava damage like with lava on floor
    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Apply damage
            PlayerHealth playerHealth = other.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(damagePerSecond * Time.deltaTime);
            }

            // Fire effects
            ParticleSystem fireEffect = other.GetComponentInChildren<ParticleSystem>();
            if (fireEffect != null)
            {
                fireEffect.Play();
            }

        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Fire effect and sound
            ParticleSystem fireEffect = other.GetComponentInChildren<ParticleSystem>();
            if (fireEffect != null)
            {
                fireEffect.Play();
            }
            AudioSource fireSound = other.GetComponentInChildren<AudioSource>();
            if (fireSound != null)
            {
                fireSound.Play();
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // Stop fire effect
            ParticleSystem fireEffect = other.GetComponentInChildren<ParticleSystem>();
            if (fireEffect != null)
            {
                fireEffect.Stop();
            }
            AudioSource fireSound = other.GetComponentInChildren<AudioSource>();
            if (fireSound != null)
            {
                fireSound.Stop();
            }

        }
    }
}
