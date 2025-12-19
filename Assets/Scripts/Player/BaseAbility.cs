using UnityEngine;

public class BaseAbility : MonoBehaviour
{
    protected Player player;

    protected GatherInput linkedInput;
    protected StateMachine linkedStateMachine;
    protected Animator linkedAnimator;
    protected PhysicsControl linkedPhysics;

    public PlayerStates.State thisAbilityState;
    public bool isPermitted;


    protected virtual void Start()
    {
        Initilization();
    }

    public virtual void EnterAbility()
    {

    }

    public virtual void ExitAbility()
    {

    }

    public virtual void ProcessAbility()
    {

    }

    public virtual void ProcessFixedAbility()
    {

    }

    public virtual void UpdateAnimator()
    {

    }

    protected virtual void Initilization()
    {
        player = GetComponent<Player>();
        if(player != null )
        {
            linkedInput = GetComponent<GatherInput>();
            linkedStateMachine = player.stateMachine;
            linkedPhysics = player.physicsControl;
            linkedAnimator = player.anim;
        }

    }

}
