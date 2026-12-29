using System;
using UnityEngine;

public class SleepAnimationBehaviour : StateMachineBehaviour
{
    public static event Action<bool> OnSleep;

    [SerializeField]
    private string petVariableName;

    [SerializeField]
    private PetVariable petVariable;

    private void Awake()
    {
        petVariable = GameObject.Find(petVariableName).GetComponent<PetVariable>();
    }

    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        OnSleep?.Invoke(true);
        if(petVariable.name == "Sleep")
        {
            petVariable.changePerSecond -= 5;
        }
        petVariable.changePerSecond *= -1;
    }

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    //override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{

    //}

    //OnStateExit is called when a transition ends and the state machine finishes evaluating this state
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        OnSleep?.Invoke(false);
        petVariable.changePerSecond *= -1;
        if (petVariable.name == "Sleep")
        {
            petVariable.changePerSecond += 5;
        }
    }

    // OnStateMove is called right after Animator.OnAnimatorMove()
    //override public void OnStateMove(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    // Implement code that processes and affects root motion
    //}

    // OnStateIK is called right after Animator.OnAnimatorIK()
    //override public void OnStateIK(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    // Implement code that sets up animation IK (inverse kinematics)
    //}
}
