using UnityEngine;

public class PhysicsControl : MonoBehaviour
{
    public Rigidbody2D rb2d;

    [Header("Coyote Time")]
    [SerializeField] private float coyoteSetTime;
    [HideInInspector] public float coyoteTimer;

    [Header("Ground")]
    [SerializeField] private float groundRayDistance;
    [SerializeField] private Transform leftGroundPoint;
    [SerializeField] private Transform rightGroundPoint;
    [SerializeField] private LayerMask whatToDetect;
    public bool isGrounded;
    private RaycastHit2D hitInfoLeft;
    private RaycastHit2D hitInfoRight;

    [Header("Ceiling")]
    [SerializeField] private float ceilingRayDistance;
    [SerializeField] private Transform ceilingCheckLeft;
    [SerializeField] private Transform ceilingCheckRight;
    public bool ceilingDetected;
    private RaycastHit2D hitInfoCeilingLeft;
    private RaycastHit2D hitInfoCelingRight;

    [Header("WallCheck")]
    [SerializeField] private float wallRayDistance;
    [SerializeField] private Transform upperPointWallCheck;
    [SerializeField] private Transform lowerPointWallCheck;
    public bool wallDetected;
    private RaycastHit2D upperWallHitInfo;
    private RaycastHit2D lowerWallHitInfo;

    [Header("Colliders")]
    [SerializeField] private CapsuleCollider2D standColl;
    [SerializeField] private BoxCollider2D crouchColl;

    [Header("Interpolation")]
    public RigidbodyInterpolation2D interpolate;
    public RigidbodyInterpolation2D extrapolate;


    private float gravityValue;


    private void Start()
    {
        gravityValue = rb2d.gravityScale;
        coyoteTimer = coyoteSetTime;
    }

    private void OnDrawGizmos()
    {
        Debug.DrawRay(ceilingCheckLeft.position,new Vector3(0,ceilingRayDistance,0));
        Debug.DrawRay(ceilingCheckRight.position, new Vector3(0, ceilingRayDistance, 0));
    }

    public float GetGravity()
    {
        return gravityValue;
    }

    private bool CheckCeiling()
    {
        hitInfoCeilingLeft = Physics2D.Raycast(ceilingCheckLeft.position, Vector2.up, ceilingRayDistance, whatToDetect);
        hitInfoCelingRight = Physics2D.Raycast(ceilingCheckRight.position, Vector2.up, ceilingRayDistance, whatToDetect);
        if(hitInfoCeilingLeft || hitInfoCelingRight)
        {
            return true;
        }

        return false;
    }

    private bool CheckWall()
    {
        upperWallHitInfo = Physics2D.Raycast(upperPointWallCheck.position,transform.right,wallRayDistance,whatToDetect);    
        lowerWallHitInfo = Physics2D.Raycast(lowerPointWallCheck.position, transform.right, wallRayDistance, whatToDetect);
        Debug.DrawRay(upperPointWallCheck.position,new Vector3(wallRayDistance,0,0),Color.red);
        Debug.DrawRay(lowerPointWallCheck.position, new Vector3(wallRayDistance, 0, 0), Color.red);

        if (upperWallHitInfo || lowerWallHitInfo)
        {
            return true;
        }

        else
        {
            return false;
        }
    }

    private bool CheckGround()
    {
        hitInfoLeft = Physics2D.Raycast(leftGroundPoint.position, Vector2.down, groundRayDistance, whatToDetect);
        hitInfoRight = Physics2D.Raycast(rightGroundPoint.position,Vector2.down,groundRayDistance, whatToDetect);

        Debug.DrawRay(leftGroundPoint.position, new Vector3(0, -groundRayDistance, 0), Color.red);
        Debug.DrawRay(rightGroundPoint.position, new Vector3(0, -groundRayDistance, 0), Color.red);

        if (hitInfoLeft|| hitInfoRight)
        {
            return true;
        }
        return false;
    }

    public void SetInterpolation()
    {
        rb2d.interpolation = interpolate;
    }

    public void SetExtrapolation()
    {
        rb2d.interpolation = extrapolate;
    }
    public void DisableGravity()
    {
        rb2d.gravityScale = 0;
    }

    public void EnableGravity()
    {
        rb2d.gravityScale = gravityValue;
    }

    public void ResetVelocity()
    {
        rb2d.linearVelocity = Vector2.zero; 
    }

    public void StandColliders()
    {
        standColl.enabled = true;
        crouchColl.enabled = false;

    }

    public void CrouchColliders()
    {
        crouchColl.enabled = true;
        standColl.enabled = false;
    }

    private void Update()
    {
        if (!isGrounded)
        {
            coyoteTimer -= Time.deltaTime;
        }
        else
        {
            coyoteTimer = coyoteSetTime;
        }
    }

    private void FixedUpdate()
    {
        isGrounded = CheckGround();
        wallDetected = CheckWall();
        ceilingDetected = CheckCeiling();
    }
}
