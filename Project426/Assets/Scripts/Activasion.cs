using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Activasion : MonoBehaviour
{
    public AudioSource Trapsound;
    public float damage;
    private Animator animator;
    // Start is called before the first frame update
    void Start()
    {
        animator = transform.GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            animator.Play("Trap");
            PlayerHealth player=other.transform.GetComponent<PlayerHealth>();
            if(player != null)
            {
                player.TakeDamage(damage);
                Trapsound.Play();
            }
            // Start resetting the Animator
            // Start resetting the Animator
            StartCoroutine(ResetAnimator());
        }
    }

    private IEnumerator ResetAnimator()
    {
        // Wait for the Trap animation to finish
        yield return new WaitForSeconds(animator.GetCurrentAnimatorStateInfo(0).length);

        // Reset the animator to its default state
        animator.Play("idle"); // Replace "Idle" with your default animation state name
    }
}
