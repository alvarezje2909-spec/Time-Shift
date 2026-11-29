using UnityEngine;

public class ClockSpin : MonoBehaviour
{
  
   

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(new Vector3(0, 90, 0) * Time.deltaTime);
    }
}
