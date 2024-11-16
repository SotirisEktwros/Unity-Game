using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    // Start is called before the first frame update
    private void OnCollisionEnter(Collision collision)
    {
        Transform hitTransfrom = collision.transform;
        if(hitTransfrom.CompareTag("Player"))
        {
            Debug.Log("Hit PLayer");
            hitTransfrom.GetComponent<PlayerHealth>().TakeDamage(10);
        }
        Destroy(gameObject);
    }
}
