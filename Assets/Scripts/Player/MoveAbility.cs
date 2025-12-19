using UnityEngine;

public class MoveAbility : BaseAbility
{
    [SerializeField] private float speed;
    private string runAnimParameterName = "Run";
    private int runParameterID;

    protected override void Initilization()
    {
        base.Initilization();
        runParameterID = Animator.StringToHash(runAnimParameterName);

    }

    public override void EnterAbility()
    {
        player.Flip();
    }

    public override void ProcessAbility()
    {
        if( linkedPhysics.isGrounded && linkedInput.horizontalInput == 0)
        {
         linkedStateMachine.ChangeState(PlayerStates.State.Idle);
        }

        if(!linkedPhysics.isGrounded)
        {
            linkedStateMachine.ChangeState(PlayerStates.State.Jump);
        }
    }

    public override void ProcessFixedAbility()
    {
        linkedPhysics.rb2d.linearVelocity = new Vector2(speed * linkedInput.horizontalInput,linkedPhysics.rb2d.linearVelocityY);
    }

    public override void UpdateAnimator()
    {
       linkedAnimator.SetBool(runParameterID,linkedStateMachine.currentState == PlayerStates.State.Run);
    }
}
