using UnityEngine;
using UnityEngine.InputSystem;

public class WallJumpAbility : BaseAbility
{
    public InputActionReference wallJumpActionRef;
    [SerializeField] private Vector2 wallJumpForce;
    [SerializeField] private float wallJumpMaxTime; //max duration of wall jump
    private float wallJumpMinTime;//min duration of wall jump
    private float wallJumpTimer; //tracks current duration of wall jump


    private void OnEnable()
    {
        wallJumpActionRef.action.performed += TryToWallJump;

    }

    private void OnDisable()
    {
        wallJumpActionRef.action.performed -= TryToWallJump;
    }

    protected override void Initilization()
    {
        base.Initilization();
        wallJumpTimer = wallJumpMaxTime;

    }

    private void TryToWallJump(InputAction.CallbackContext value)
    {
        if (!isPermitted || linkedStateMachine.currentState == PlayerStates.State.Knockback)
        {
            return;
        }

        if (EvaluateWallJumpConditions())
        {
            linkedStateMachine.ChangeState(PlayerStates.State.WallJump);
            wallJumpTimer = wallJumpMaxTime;
            wallJumpMinTime = 0.15f;
            //Flip player and add velocity
            player.ForceFlip();
            if (player.facingRight)
            {
                linkedPhysics.rb2d.linearVelocity = new Vector2(wallJumpForce.x, wallJumpForce.y);
            }
            else
            {
                linkedPhysics.rb2d.linearVelocity = new Vector2(-wallJumpForce.x, wallJumpForce.y);
            }
        }
    }

    public override void ProcessAbility()
    {
        wallJumpTimer -= Time.deltaTime;
        wallJumpMinTime -= Time.deltaTime;

        if(wallJumpMinTime < 0 && linkedPhysics.isGrounded)
        {
            if(linkedInput.horizontalInput != 0)
            {
                linkedStateMachine.ChangeState(PlayerStates.State.Run);
            }
            else
            {
                linkedStateMachine.ChangeState(PlayerStates.State.Idle);
                return;
            }
        }

        if (wallJumpTimer <= 0)
        {
            if (linkedPhysics.isGrounded)
            {
                linkedStateMachine.ChangeState(PlayerStates.State.Idle);
            }
            else
            {
                linkedStateMachine.ChangeState(PlayerStates.State.Jump);
                return;
            }
        }

        if (wallJumpMinTime  < 0 && linkedPhysics.wallDetected)
        {
            linkedStateMachine.ChangeState(PlayerStates.State.WallSlide);
            wallJumpTimer = -1;
            
        }

       
    }

    private bool EvaluateWallJumpConditions()
    {
        if(linkedPhysics.isGrounded || !linkedPhysics.wallDetected)
        {
            return false;
        }
        return true;
    }
}
