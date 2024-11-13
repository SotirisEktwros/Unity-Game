using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public abstract class Interactable : MonoBehaviour
{
    //message that appears to rhe palyer when interact with interactable
    public string promptMessage;

    //from player script
    public void BaseInteract()
    {
        Interact();

    }

   protected virtual void Interact()
    {
        //template for subclasses
    }
}
