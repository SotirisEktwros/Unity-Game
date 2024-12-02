using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LavaRoomKeypad : Interactable
{
    [SerializeField]
    private GameObject LavaRoomDoor;
    private bool LavaDoorOpen;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
    protected override void Interact()
    {
        LavaDoorOpen = !LavaDoorOpen;
        LavaRoomDoor.GetComponent<Animator>().SetBool("LavaDoorOpen", LavaDoorOpen);

    }
}