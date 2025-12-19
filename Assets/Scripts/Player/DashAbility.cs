using UnityEngine;
using UnityEngine.InputSystem;

public class DashAbility : BaseAbility
{
    public InputActionReference dashActionRef;
    [SerializeField] private float dashForce;
    [SerializeField] private float maxDashDuration;
    private float dashTimer;

    private string dashAnimParameterName = "Dash";
    private int dashParameterID;

    protected override void Initilization()
    {
        base.Initilization();
        dashParameterID = Animator.StringToHash(dashAnimParameterName);
    }

    private void OnEnable()
    {
        dashActionRef.action.performed += TryToDash;
    }

    private void OnDisable()
    {
        dashActionRef.action.performed -= TryToDash;
    }

    public override void EnterAbility()
    {
        player.playerStats.DisableDamage();
    }

    private void TryToDash(InputAction.CallbackContext value)
    {
        if (!isPermitted || linkedStateMachine.currentState == PlayerStates.State.Knockback)
        {
            return;
        }

        if(linkedStateMachine.currentState == PlayerStates.State.Dash || linkedPhysics.wallDetected) //OPTIONAL: If you don't want player to dash while crouching add || linkedStateMachine.currentState == PlayerStates.State.Crouch
        {
            return;
        }

        linkedStateMachine.ChangeState(PlayerStates.State.Dash);
        linkedPhysics.DisableGravity();
        linkedPhysics.ResetVelocity();

        if (player.facingRight)
        {
            linkedPhysics.rb2d.linearVelocityX = dashForce; 
        } else
        {
            linkedPhysics.rb2d.linearVelocityX = -dashForce;
        }

        dashTimer = maxDashDuration;

    }

    public override void ProcessAbility()
    {
        dashTimer -= Time.deltaTime;
        if(linkedPhysics.wallDetected)
        {
            dashTimer = -1;
        }
        
        if(dashTimer <= 0)
        {
            if(linkedPhysics.isGrounded)
            {
                linkedStateMachine.ChangeState(PlayerStates.State.Idle);
            }
            else
            {
                linkedStateMachine.ChangeState(PlayerStates.State.Jump);
            }
        }
    }

    public override void ExitAbility()
    {
        linkedPhysics.EnableGravity();
        //optional
        linkedPhysics.ResetVelocity();
        player.playerStats.EnableDamage();
    }

    public override void UpdateAnimator()
    {
        linkedAnimator.SetBool(dashParameterID, linkedStateMachine.currentState == PlayerStates.State.Dash);
    }

}
