using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.ProBuilder.Shapes;

public class AnimateCube : Interactable
{
    [SerializeField]
    private GameObject spinCube;
    private bool Spin;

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
        Spin = !Spin;
        spinCube.GetComponent<Animator>().SetBool("Spin", spinCube);

    }
}
