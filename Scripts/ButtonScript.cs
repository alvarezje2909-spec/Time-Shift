using UnityEngine;

public class ButtonScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public ButtonPuzzle Puzzle;

    public int NumberFlip1;

    public int NumberFlip2;

    public int NumberFlip3;

    public int NumberFlip4;

    public int MaterialFlip;

    public Light Power;

    public Renderer PowerLight;

    public Material PowerOnMaterial;

    public Material PowerOffMaterial;

    public AudioSource source;

    public AudioClip Electricclip;


    void Start()
    {
        
        Power.color = Color.red;

        PowerLight.material = PowerOffMaterial;
    }

    // Update is called once per frame
    void Update()
    {
        if(MaterialFlip > 0)
        {

            Power.color = Color.red;

            PowerLight.material = PowerOffMaterial;
        }

        if (MaterialFlip < 0)
        {

            Power.color = Color.green;

            PowerLight.material = PowerOnMaterial;

        }
       
    }

    public void ElectricBox()
    {

            Puzzle.IntheFutureSwitch1 *= NumberFlip1;

            Puzzle.IntheFutureSwitch2 *= NumberFlip2;

            Puzzle.IntheFutureSwitch3 *= NumberFlip3;

            Puzzle.IntheFutureSwitch4 *= NumberFlip4;

            MaterialFlip *= -1;

            source.PlayOneShot(Electricclip);
        }
    }


