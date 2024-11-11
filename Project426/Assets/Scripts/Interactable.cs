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
        Intercat();

    }

   protected virtual void Intercat()
    {
        //template for subclasses
    }
}
