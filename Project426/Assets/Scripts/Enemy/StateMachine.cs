using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StateMachine : MonoBehaviour
{
    public BaseState activeState;
    public PatrolState patrolState;

    public void Initialise()
    {
        patrolState = new PatrolState();
        changeState(patrolState);
    }

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (activeState != null)
        {
            activeState.Perform();
        }
    }

    public void changeState(BaseState newState)
    {
        // Check activeState != null
        if (activeState != null)
        {

            // Cleanup
            activeState.Exit();
        }
        // Change to new state
        activeState = newState;

        // make sure new state isnt null
        if (activeState != null)
        {
            // Setup new state
            activeState.stateMachine = this;
            // Assign state enemy class
            activeState.enemy = GetComponent<Enemy>();
            activeState.Enter();
        }
    }
}
