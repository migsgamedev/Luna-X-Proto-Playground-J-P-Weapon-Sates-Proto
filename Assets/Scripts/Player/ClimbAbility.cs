using UnityEditor.Timeline;
using UnityEngine;
using UnityEngine.InputSystem;

public class ClimbAbility : BaseAbility
{
    public InputActionReference ladderActionRef;
    [SerializeField] private float climbSpeed;
    [SerializeField] private float setMinLadderTime;
    private float minimumLadderTime;
    private bool climb;
    public bool canGoOnLadder;

    private string ladderParameterName = "Ladder";
    private int ladderParameterID;

    protected override void Initilization()
    {
        base.Initilization();
        ladderParameterID = Animator.StringToHash(ladderParameterName);
        minimumLadderTime = setMinLadderTime;
    }

    private void OnEnable()
    {
        ladderActionRef.action.performed += TryToClimb;
        ladderActionRef.action.canceled += StopClimb;
    }

    private void OnDisable()
    {
        ladderActionRef.action.performed -= TryToClimb;
        ladderActionRef.action.canceled -= StopClimb;
    }

    private void TryToClimb(InputAction.CallbackContext value)
    {
        if (!isPermitted || linkedStateMachine.currentState == PlayerStates.State.Knockback)
        {
            return;
        }

        linkedAnimator.enabled = true;

        if (linkedStateMachine.currentState == PlayerStates.State.Ladders || linkedStateMachine.currentState == PlayerStates.State.Dash || !canGoOnLadder)
        {
            return ;
        }

        linkedStateMachine.ChangeState(PlayerStates.State.Ladders);
        linkedPhysics.DisableGravity();
        linkedPhysics.ResetVelocity();
        climb = true;
        minimumLadderTime = setMinLadderTime;
        
    }

    private void StopClimb(InputAction.CallbackContext value)
    {
        if (!isPermitted)
        {
            return;
        }

        if(linkedStateMachine.currentState != PlayerStates.State.Ladders)
        {
            return;
        }

        linkedPhysics.ResetVelocity();
        linkedAnimator.enabled = false;
    }

    public override void ProcessAbility()
    {
        if (climb)
        {
            minimumLadderTime -= Time.deltaTime;
        }

        if(linkedInput.horizontalInput != 0)
        {
            linkedStateMachine.ChangeState(PlayerStates.State.Jump);
            //linkedPhysics.EnableGravity();
            return; 
        }

        if (canGoOnLadder == false)
        {
            if(linkedPhysics.isGrounded == false)
            {
                linkedStateMachine.ChangeState(PlayerStates.State.Jump);
                //linkedPhysics.EnableGravity();
            }
        }

        if(linkedPhysics.isGrounded && minimumLadderTime <= 0)
        {
            linkedStateMachine.ChangeState(PlayerStates.State.Idle);
            //linkedPhysics.EnableGravity();
        }
    }

    public override void ProcessFixedAbility()
    {
        if (climb)
        {
            linkedPhysics.rb2d.linearVelocity = new Vector2(0,linkedInput.verticalInput * climbSpeed);
        }
    }


    public override void ExitAbility()
    {
        linkedPhysics.EnableGravity();
        climb = false;
        linkedAnimator.enabled = true;
    }

    public override void UpdateAnimator()
    {
        linkedAnimator.SetBool(ladderParameterID,linkedStateMachine.currentState == PlayerStates.State.Ladders);
    }

}
