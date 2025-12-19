using UnityEngine;
using UnityEngine.InputSystem;

public class MultipleJumpAbility : BaseAbility
{
    public InputActionReference jumpActionRef;

    [SerializeField] private int maxNumberOfJumps;
    private int numberOfJumps;
    private bool canActivateAdditionalJumps;

    [SerializeField] private float jumpForce;
    [SerializeField] private float airSpeed;
    [SerializeField] private float minAirTime; //Counter to prevent some errors when changing states. min time player needs to be in the air after jumping.
    private float startMinAirTime;

    [SerializeField] private float setMaxJumpTime;
    private float jumpTimer;
    private bool jumping;
    [SerializeField] private float gravityDivider;

    private string jumpAnimParameterName = "Jump";
    private string ySpeedAnimParameterName = "ySpeed";
    private int jumpParameterID;
    private int ySpeedParameterID;

    protected override void Initilization()
    {
        base.Initilization();
        startMinAirTime = minAirTime;
        numberOfJumps = maxNumberOfJumps;
        jumpParameterID = Animator.StringToHash(jumpAnimParameterName);
        ySpeedParameterID = Animator.StringToHash(ySpeedAnimParameterName);
    }


    private void OnEnable()
    {
        jumpActionRef.action.performed += TryToJump;
        jumpActionRef.action.canceled += StopJump;
    }

    private void OnDisable()
    {
        jumpActionRef.action.performed -= TryToJump;
        jumpActionRef.action.canceled -= StopJump;

    }

    public override void ProcessAbility()
    {
        player.Flip();
        minAirTime -= Time.deltaTime;

        if (jumping)
        {
            jumpTimer -= Time.deltaTime;
            if (jumpTimer <= 0)
            {
                jumping = false;
            }
        }

        if (linkedPhysics.isGrounded && minAirTime < 0)
        {
            if (linkedInput.horizontalInput != 0)
            {
                linkedStateMachine.ChangeState(PlayerStates.State.Run);
            }
            else
            {
                linkedStateMachine.ChangeState(PlayerStates.State.Idle);
            }
        }

        if (!linkedPhysics.isGrounded && linkedPhysics.wallDetected)
        {
            if (linkedPhysics.rb2d.linearVelocityY < 0)
            {
                linkedStateMachine.ChangeState(PlayerStates.State.WallSlide);
            }
        }
    }

    public override void ProcessFixedAbility()
    {

        if (!linkedPhysics.isGrounded)
        {
            if (jumping)
            {
                linkedPhysics.rb2d.linearVelocity = new Vector2(airSpeed * linkedInput.horizontalInput, jumpForce);
            }
            else
            {
                linkedPhysics.rb2d.linearVelocity = new Vector2(airSpeed * linkedInput.horizontalInput, Mathf.Clamp(linkedPhysics.rb2d.linearVelocityY, -10, jumpForce));
            }
        }

        if (linkedPhysics.rb2d.linearVelocityY < 0)
        {
            linkedPhysics.rb2d.gravityScale = linkedPhysics.GetGravity() / gravityDivider;
        }
    }

    private void TryToJump(InputAction.CallbackContext value)
    {
        if (!isPermitted || linkedStateMachine.currentState == PlayerStates.State.Knockback)
        {
            return;
        }

        if (linkedStateMachine.currentState == PlayerStates.State.Ladders)
        {
            linkedStateMachine.ChangeState(PlayerStates.State.Jump);
            linkedPhysics.rb2d.linearVelocity = new Vector2(airSpeed * linkedInput.horizontalInput, 0);
            minAirTime = startMinAirTime;
            jumping = true;
            jumpTimer = setMaxJumpTime;
            numberOfJumps = maxNumberOfJumps;
            canActivateAdditionalJumps = true;
            numberOfJumps -= 1;
            return;

        }

        if (linkedPhysics.coyoteTimer > 0)
        {
            linkedStateMachine.ChangeState(PlayerStates.State.Jump);
            linkedPhysics.rb2d.linearVelocity = new Vector2(airSpeed * linkedInput.horizontalInput, jumpForce);
            minAirTime = startMinAirTime;
            linkedPhysics.coyoteTimer = -1;
            jumping = true;
            jumpTimer = setMaxJumpTime;
            numberOfJumps = maxNumberOfJumps;
            canActivateAdditionalJumps = true;
            numberOfJumps -= 1;
            return;
        }

        if(numberOfJumps > 0 && canActivateAdditionalJumps)
        {
            linkedPhysics.EnableGravity();
            linkedPhysics.rb2d.linearVelocity = new Vector2(airSpeed * linkedInput.horizontalInput, jumpForce);
            minAirTime = startMinAirTime;
            linkedPhysics.coyoteTimer = -1;
            jumping = true;
            jumpTimer = setMaxJumpTime;
          
            numberOfJumps -= 1;
        }

        else
        {
            canActivateAdditionalJumps = false;
        }
    }


    private void StopJump(InputAction.CallbackContext value)
    {
        jumping = false;
    }

    public override void ExitAbility()
    {
        linkedPhysics.EnableGravity();
        canActivateAdditionalJumps |= false;
    }

    public override void UpdateAnimator()
    {
        linkedAnimator.SetBool(jumpParameterID, linkedStateMachine.currentState == PlayerStates.State.Jump || linkedStateMachine.currentState == PlayerStates.State.WallJump);
        linkedAnimator.SetFloat(ySpeedParameterID, linkedPhysics.rb2d.linearVelocityY);
    }

    public void SetMaxJumpNumber(int maxJumps)
    {
        maxNumberOfJumps = maxJumps;
    }
}
