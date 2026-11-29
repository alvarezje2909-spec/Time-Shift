using Unity.VectorGraphics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ShiftStart : MonoBehaviour
{
    public int Clicks;

    public Transform Camera;

    public GameObject NextPoint;

    public float Speed;

    public float MoveTowards;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
      
    }

    public void OnClick()
    {
        if (Clicks == 1)
        {
            Camera.transform.position = Vector3.MoveTowards(Camera.transform.position, NextPoint.transform.position, MoveTowards);
        }

        if (Clicks == 2)
        {
            SceneManager.LoadScene("SampleScene");
        }

        Clicks += 1;
    }
}
