using UnityEngine;
using UnityEngine.Rendering;

public class ButtonPuzzle : MonoBehaviour
{
    public GameObject house1;

    public GameObject house2;

    public GameObject house3;

    public GameObject house4;

    public float IntheFutureSwitch1;

    public float IntheFutureSwitch2;

    public float IntheFutureSwitch3;

    public float IntheFutureSwitch4;

    public bool IntheFuture1;

    public bool IntheFuture2;

    public bool IntheFuture3;

    public bool IntheFuture4;

 


    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (IntheFutureSwitch1 < 0)
        {
            IntheFuture1 = true;
        }
        else if (IntheFutureSwitch1 > 0)
        {
            IntheFuture1 = false;
        }

        if (IntheFutureSwitch2 < 0)
        {
            IntheFuture2 = true;
        }
        else if (IntheFutureSwitch2 > 0)
        {
            IntheFuture2 = false;
        }

        if (IntheFutureSwitch3 < 0)
        {
            IntheFuture3 = true;
        }
        else if (IntheFutureSwitch3 > 0)
        {
            IntheFuture3 = false;
        }

        if (IntheFutureSwitch4 < 0)
        {
            IntheFuture4 = true;
        }
        else if (IntheFutureSwitch4 > 0)
        {
            IntheFuture4 = false;
        }



        house1.gameObject.SetActive(IntheFuture1);

        house2.gameObject.SetActive(IntheFuture2);

        house3.gameObject.SetActive(IntheFuture3);

        house4.gameObject.SetActive(IntheFuture4);

    }

}
