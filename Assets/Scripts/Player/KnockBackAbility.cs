using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class KnockBackAbility : BaseAbility
{
    private Coroutine currentKnockBack;

    public override void ExitAbility()
    {
        currentKnockBack = null;
    }

    public void StartSwingKnockBack(float duration, Vector2 force,int direction)
    {
        if(player.playerStats.GetCanTakeDamage() == false)
        {
            return;
        }

        if(currentKnockBack == null)
        {
            currentKnockBack = StartCoroutine(SwingKnockBack(duration,force,direction));
        }
        else
        {
            //do nothing
            //StopCoroutine(CurrentKnockBack);
            //currentKnockBack = StartCoroutine(SwingKnockBack(duration,force,direction));

        }
    }

    public void StartKnockBack(float duration,Vector2 force, Transform enemyObject)
    {
        if (player.playerStats.GetCanTakeDamage() == false)
        {
            return;
        }
        if (currentKnockBack == null)
        {
            currentKnockBack = StartCoroutine(KnockBack(duration,force,enemyObject));
        }
        else
        {
            //do nothing OR
            StopCoroutine(currentKnockBack);
            currentKnockBack = StartCoroutine(KnockBack(duration, force, enemyObject));
        }
    }

    public IEnumerator KnockBack(float duration, Vector2 force,Transform enemyObject)
    {
        linkedStateMachine.ChangeState(PlayerStates.State.Knockback);
        linkedPhysics.ResetVelocity();
        if(transform.position.x  >= enemyObject.transform.position.x)
        {
            linkedPhysics.rb2d.linearVelocity = force;
        }
        else
        {
            linkedPhysics.rb2d.linearVelocity = new Vector2(-force.x,force.y);

        }

        yield return new WaitForSeconds(duration);
        
        //return to other states

        if(player.playerStats.GetCurrentHealth() > 0)
        {
            if (linkedPhysics.isGrounded)
            {
                if(linkedInput.horizontalInput != 0)
                {
                    linkedStateMachine.ChangeState(PlayerStates.State.Run);
                }
                else
                {
                    linkedStateMachine.ChangeState(PlayerStates.State.Idle);
                }
                 
            }
            else
            {
                linkedStateMachine.ChangeState(PlayerStates.State.Jump);
            }
        }
        else
        {
            linkedStateMachine.ChangeState(PlayerStates.State.Dead);
        }
    }

    public IEnumerator SwingKnockBack(float duration, Vector2 force, int direction)
    {
        linkedStateMachine.ChangeState(PlayerStates.State.Knockback);
        linkedPhysics.ResetVelocity();
        force.x *= direction;
        linkedPhysics.rb2d.linearVelocity = force;
        yield return new WaitForSeconds(duration);

        if (player.playerStats.GetCurrentHealth() > 0)
        {
            if (linkedPhysics.isGrounded)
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
            else
            {
                linkedStateMachine.ChangeState(PlayerStates.State.Jump);
            }
        }
        else
        {
            linkedStateMachine.ChangeState(PlayerStates.State.Dead);
        }
    }

    public override void UpdateAnimator()
    {
        linkedAnimator.SetBool("KnockBack", linkedStateMachine.currentState == PlayerStates.State.Knockback);
    }
}
