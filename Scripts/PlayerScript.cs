using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerScript : MonoBehaviour
{
    public InputAction Move;

    public InputAction JumpButton;

    public Rigidbody rb;

    public Transform final;

    public Vector2 Movement;

    public Rigidbody Rigidbody;

    public AudioSource audioSource;

    public AudioClip futureclip;

    public AudioClip PastClip;

    public float speed;

    public Transform PastTeleporter;

    public Transform FutureTeleporter;

    public float Offset;

    public float Offset2;

    public Material PastSky;

    public Material FutureSky;

    public float JumpDown;

    public float JumpForce;


    void Start()
    {
        Move.Enable();

        JumpButton.Enable();

         RenderSettings.skybox = PastSky;

        audioSource.clip = PastClip;
        audioSource.Play();
    }

    // Update is called once per frame
    void Update()
    {
        PlayerMove();
        if (JumpButton.IsPressed())
        {
            Jump();
        }
 
    }

    public void PlayerMove()
    {

        Movement = Move.ReadValue<Vector2>();

        Vector3 player = transform.forward * Movement.y + transform.right * Movement.x;

        Rigidbody.linearVelocity = new Vector3(player.x * speed, Rigidbody.linearVelocity.y, player.z * speed);

    }

    public void Jump()
    {
        Ray ray = new Ray(transform.position, Vector3.down);
        RaycastHit hit;
        
        if (Physics.Raycast(ray, out hit, JumpDown))
        {
            rb.AddForce(Vector3.up * JumpForce, ForceMode.Impulse);
        }
        
    }

    public void finale()
    {
        transform.position = final.position;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Teleporter 1"))
        {
            transform.position = new Vector3(PastTeleporter.position.x, PastTeleporter.position.y + Offset2, PastTeleporter.position.z + Offset);

            RenderSettings.skybox = FutureSky;

            Debug.Log("Future");

            audioSource.clip = futureclip;
            audioSource.Play();

           ;

        }

        if (collision.gameObject.CompareTag("Teleporter 2"))
        {
            transform.position = new Vector3(FutureTeleporter.position.x, FutureTeleporter.position.y + Offset2, FutureTeleporter.position.z + Offset);

            RenderSettings.skybox = PastSky;

            Debug.Log("Past");

            audioSource.clip = PastClip;
            audioSource.Play();
        }
    }

    private void OnDrawGizmos()
    {
        Ray ray = new Ray(transform.position, Vector3.down);
        Gizmos.DrawRay(ray.origin, ray.direction * JumpDown);

    }
}
