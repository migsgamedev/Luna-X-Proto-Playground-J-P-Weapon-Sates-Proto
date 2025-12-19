using UnityEngine;

public class ParallaxEffect : MonoBehaviour
{
    [SerializeField] private float xParallax;
    [SerializeField] private float yParallax;
    private float spriteLength;
    private Camera cam;
    private Vector3 deltaMovement;
    private Vector3 lastCameraPosition;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cam = Camera.main;
        lastCameraPosition = cam.transform.position;
        spriteLength = GetComponent<SpriteRenderer>().bounds.size.x;
    }

    private void LateUpdate()
    {
        deltaMovement = cam.transform.position - lastCameraPosition;
        transform.position += new Vector3(deltaMovement.x * xParallax, deltaMovement.y * yParallax);
        lastCameraPosition = cam.transform.position;

        if(cam.transform.position.x - transform.position.x >= spriteLength)
        {
            transform.position = new Vector3(cam.transform.position.x + spriteLength, transform.position.y);
        }
        else if(transform.position.x - cam.transform.position.x >= spriteLength)
        {
            transform.position = new Vector3(cam.transform.position.x - spriteLength,transform.position.y);
        }
    }
}
