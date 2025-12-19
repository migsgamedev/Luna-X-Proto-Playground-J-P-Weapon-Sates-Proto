using UnityEngine;

public class WeaponPositionController : MonoBehaviour
{
    [System.Serializable]
    public class WeaponPosition
    {
        public Vector3 position;
        public Vector3 rotation;
        public Vector3 scale = Vector3.one;
    }

    [Header("State Positions")]
    public WeaponPosition idlePosition;
    public WeaponPosition runPosition;
    public WeaponPosition crouchPosition;
    public WeaponPosition dashPosition;
    public WeaponPosition wallJumpPosition;

    [Header("References")]
    [SerializeField] private Transform armsTransform;
    [SerializeField] private Transform[] muzzlePoints; // Handgun, MachineGun, Shotgun

    private PlayerState currentState = PlayerState.Idle;

    public enum PlayerState
    {
        Idle, Move, WallJump, WallSlide, Dash,
        Climb, Crouch, CrouchMove, Knockback
    }

    public void SetState(PlayerState newState)
    {
        currentState = newState;
        UpdateWeaponPosition();
    }

    private void UpdateWeaponPosition()
    {
        if (armsTransform == null) return;

        switch (currentState)
        {
            case PlayerState.Idle:
                ApplyPosition(idlePosition);
                SetMuzzlePointsActive(true);
                break;

            case PlayerState.Move:
                ApplyPosition(runPosition);
                SetMuzzlePointsActive(true);
                break;

            case PlayerState.Crouch:
            case PlayerState.CrouchMove:
                ApplyPosition(crouchPosition);
                SetMuzzlePointsActive(true);
                break;

            case PlayerState.Dash:
                ApplyPosition(dashPosition);
                SetMuzzlePointsActive(true);
                break;

            case PlayerState.WallJump:
                ApplyPosition(wallJumpPosition);
                SetMuzzlePointsActive(true);
                break;

            case PlayerState.Climb:
            case PlayerState.WallSlide:
            case PlayerState.Knockback:
                // Hide weapon for these states
                armsTransform.gameObject.SetActive(false);
                SetMuzzlePointsActive(false);
                break;
        }
    }

    private void ApplyPosition(WeaponPosition pos)
    {
        armsTransform.gameObject.SetActive(true);
        armsTransform.localPosition = pos.position;
        armsTransform.localEulerAngles = pos.rotation;
        armsTransform.localScale = pos.scale;
    }

    private void SetMuzzlePointsActive(bool active)
    {
        foreach (Transform muzzlePoint in muzzlePoints)
        {
            if (muzzlePoint != null)
                muzzlePoint.gameObject.SetActive(active);
        }
    }
}