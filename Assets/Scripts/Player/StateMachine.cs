using UnityEngine;

public class StateMachine 
{
    public PlayerStates.State previousState;
    public PlayerStates.State currentState;
    public BaseAbility[] abilitiesArray;

    public void ChangeState(PlayerStates.State newstate)
    {
        foreach (BaseAbility ability in abilitiesArray)
        {
            if (ability.thisAbilityState == newstate)
            {
                if (!ability.isPermitted)
                {
                    return;
                }
               
            }
        }

        foreach (BaseAbility ability in abilitiesArray)
        {
            if(ability.thisAbilityState == currentState)
            {
                ability.ExitAbility();
                previousState = currentState;
            }
        }

        foreach (BaseAbility ability in abilitiesArray)
        {
            if(ability.thisAbilityState == newstate)
            {
                if(ability.isPermitted)
                {
                    currentState = newstate;
                    ability.EnterAbility();
                }
                break;
            }
        }
    }

    public void ForceChange(PlayerStates.State newstate) 
        {
        previousState = currentState;
        currentState = newstate;
        } 
}
