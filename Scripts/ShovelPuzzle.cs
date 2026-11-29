using Unity.VisualScripting;
using UnityEngine;

public class ShovelPuzzle : MonoBehaviour
{
    public GameObject seeds;

    public int seedsSpawn;

    public AudioSource source;

    public AudioClip ShovelClip;

    public float Offset;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("Shovel") && (seedsSpawn == 0))
        {
            
                Instantiate(seeds, new Vector3(transform.position.x, transform.position.y + Offset, transform.position.z), Quaternion.identity);
                seedsSpawn = 1;
            source.PlayOneShot(ShovelClip);
            
        }
    }
}
