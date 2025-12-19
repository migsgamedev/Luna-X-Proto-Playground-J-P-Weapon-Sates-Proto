using UnityEngine;

public class WallSlideAbility : BaseAbility
{
    [SerializeField] private float maxSlideSpeed;
    private string wallSlideAnimParameterName = "WallSlide";
    private int wallSlideParameterID;

    protected override void Initilization()
    {
        base.Initilization();
        wallSlideParameterID = Animator.StringToHash(wallSlideAnimParameterName);
    }


    public override void EnterAbility()
    {
        linkedPhysics.rb2d.linearVelocity = Vector2.zero;
    }
    public override void ProcessAbility()
    {
        if (linkedPhysics.isGrounded)
        {
            linkedStateMachine.ChangeState(PlayerStates.State.Idle); 
            return;
        }

        if(player.facingRight && linkedInput.horizontalInput < 0)
        {
            linkedStateMachine.ChangeState(PlayerStates.State.Jump);
            linkedPhysics.wallDetected = false;
            linkedAnimator.SetBool("WallSlide", false);
            return;
        }
        if(!player.facingRight && linkedInput.horizontalInput > 0)
        {
            linkedStateMachine.ChangeState(PlayerStates.State.Jump);
            linkedPhysics.wallDetected = false;
            linkedAnimator.SetBool("WallSlide", false);
            return;
        }
        if (!linkedPhysics.wallDetected)
        {
            linkedStateMachine.ChangeState(PlayerStates.State.Jump);
        }

    }
    public override void ProcessFixedAbility()
    {
        linkedPhysics.rb2d.linearVelocityY = Mathf.Clamp(linkedPhysics.rb2d.linearVelocityY, -maxSlideSpeed, 1);
    }

    public override void UpdateAnimator()
    {
        linkedAnimator.SetBool(wallSlideParameterID, linkedStateMachine.currentState == PlayerStates.State.WallSlide);
    }
}
