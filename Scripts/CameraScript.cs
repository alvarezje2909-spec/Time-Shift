using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.InputSystem;
using UnityEngine.VFX;

public class CameraScript : MonoBehaviour
{

    public Transform Player;

    public Transform HoldPoint;

    public GameObject hitObject;

    public Rigidbody hitRigidbody;

    public AudioSource Audio;

    public AudioClip GrabClip;

    public GameObject InteractItem;

    public GameObject InteractElectric;

    public float ItemSpeed;

    public Vector3 LocalScale;

    public Vector3 Itemrb;

    public Rigidbody rb;

    public LayerMask Item;

    public InputAction Hold;

    public InputAction Electrcity;

    public LayerMask ElectricBox;

    public float ObjectDistance;

    public float reach;
    
    public float Xsen;

    public float Ysen;

    public float MouseX;

    public float MouseY;

    public float CameraX;

    public float CameraY;


    void Start()
    {
       
        
        Hold.Enable();
        Electrcity.Enable();
        InteractElectric.SetActive(false);
        InteractItem.SetActive(false);

    }

    // Update is called once per frame
    void Update()
    {
        CameraMovement();
        Grab();
        Electric();
    }

    public void CameraMovement()
    {
        Vector2 mouse = Mouse.current.delta.ReadValue();

        MouseX = mouse.x * Xsen * Time.deltaTime;

        MouseY = mouse.y * Ysen * Time.deltaTime;

        CameraX += MouseX;

        CameraY -= MouseY;

        CameraY = Mathf.Clamp(CameraY, -90f, 90f);

        transform.localEulerAngles = Vector3.right * CameraY;

        Player.rotation = Quaternion.Euler(0, CameraX, 0);

    }    

    public void Grab()
    {

        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;
        
        if (Physics.Raycast(ray, out hit, reach, Item))
        {
           
                InteractItem.SetActive(true);
                hitObject = hit.transform.gameObject;
                rb = hit.rigidbody;
            
        }
        else
        {
            InteractItem.SetActive(false);
        }

        if (Hold.IsPressed())
        {
            if (hitObject != null)
            {
                Debug.Log("Item Grabed");
                rb.linearVelocity = (HoldPoint.position - rb.position) * ItemSpeed;
                rb.useGravity = false;
            }

        }

        if (Hold.WasPressedThisFrame())
        { 
            Audio.PlayOneShot(GrabClip);
        }

        if (!Hold.IsPressed())
        {
           if (hitObject != null && rb != null)
            {
            hitObject.transform.SetParent(null);
            rb.useGravity = true;
            rb = null;
                hitObject = null;

            }
        }  




    }

    public void Electric()
    {
        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, reach, ElectricBox))
        {
            InteractElectric.SetActive(true);
            if (Electrcity.WasPressedThisFrame())
            {
                if (hit.collider != null)
                {
                    if (hit.collider.TryGetComponent<ButtonScript>(out ButtonScript buttonScript))
                    {
                        buttonScript.ElectricBox();
                    }
                }

            }
        }
        else
        {
            InteractElectric.SetActive(false);
        }
    }
public void OnDrawGizmos()
    {
        Ray ray = new Ray(transform.position, transform.forward);
        RaycastHit hit;
        Gizmos.DrawRay(ray.origin, ray.direction * reach);

        if (Physics.Raycast(ray, out hit, reach, Item))
        {
            Gizmos.color = Color.green;
            Debug.Log("Item in reach");
        }
        else
        {
            Gizmos.color = Color.red;
        }
    }
}
