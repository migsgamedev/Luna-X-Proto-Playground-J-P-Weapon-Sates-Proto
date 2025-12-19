using UnityEngine;

public class IdleAbility : BaseAbility
{
    private string idleAnimParameterName = "Idle";
    private int idleParameterInt; //The ID of the parameter

    public override void EnterAbility()
    {
        linkedPhysics.rb2d.linearVelocityX = 0;
    }

    protected override void Initilization()
    {
        base.Initilization();
        idleParameterInt = Animator.StringToHash(idleAnimParameterName); // this function will take the parameter name and generate a integer ID.
    }

    public override void ProcessAbility()
    {
        
        if(linkedInput.horizontalInput != 0) //Is the horizontal input being changed
        {
            player.Flip();//Check if the input is less or greater than zero and will flip the player accordingly
            linkedStateMachine.ChangeState(PlayerStates.State.Run);
        }

    }

    public override void UpdateAnimator()
    {
        linkedAnimator.SetBool(idleParameterInt, linkedStateMachine.currentState == PlayerStates.State.Idle);
    }
}
