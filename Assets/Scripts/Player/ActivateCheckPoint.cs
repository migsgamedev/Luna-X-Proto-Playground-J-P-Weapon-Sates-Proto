using UnityEngine;
using UnityEngine.InputSystem;

public class ActivateCheckPoint : MonoBehaviour
{
    public InputActionReference ActivateCheck;
    [HideInInspector]
    public CheckPoint checkPoint;

    private void OnEnable()
    {
        ActivateCheck.action.performed += TryToActivate;
    }
    private void OnDisable()
    {
        ActivateCheck.action.performed -= TryToActivate;
    }

    private void TryToActivate(InputAction.CallbackContext value)
    {
        if(checkPoint == null)
        {
            return;  
        }
        //Activate CheckPoint
        checkPoint.Activate();
    }
}
