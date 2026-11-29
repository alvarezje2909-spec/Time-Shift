using TMPro;
using UnityEngine;

public class CratePuzzle : MonoBehaviour
{
    public Transform FutureItem;

    public float Offsetx;

    public float Offsetz;
    void Start()
    {
       
    }

    // Update is called once per frame
    void Update()
    {
        FutureItemMovement();
    }

    public void FutureItemMovement()
    {

        FutureItem.position = new Vector3(transform.position.x - Offsetx, transform.position.y, transform.position.z - Offsetz);
      
    }
}
