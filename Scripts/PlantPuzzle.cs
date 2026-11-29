using UnityEngine;

public class PlantPuzzle : MonoBehaviour
{
    public GameObject Tree;

    public GameObject WaterTower1;

    public GameObject WaterTower2;

    public AudioSource source;

    public AudioClip PlantClip;



    void Start()
    {
        if (Tree != null)
            Tree.SetActive(false);
        if (WaterTower1 != null)
            WaterTower1.SetActive(false);
        if (WaterTower2 != null)
            WaterTower2.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("Seed"))
        {
            if (Tree != null)
                Tree.SetActive(true);
            if (WaterTower1 != null)
                WaterTower1.SetActive(false);
            if (WaterTower2 != null)
                WaterTower2.SetActive(false);

            source.PlayOneShot(PlantClip);
            
        }
      
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Seed"))
        {
            if (Tree != null)
                Tree.SetActive(false);       
            if (WaterTower1 != null)
                WaterTower1.SetActive(false); 
            if (WaterTower2 != null)
                WaterTower2.SetActive(true);  
        }
    }
}
