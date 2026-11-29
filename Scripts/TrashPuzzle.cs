using JetBrains.Annotations;
using UnityEngine;

public class TrashPuzzle : MonoBehaviour
{

    public int trashPileHeight = 7;

    public float HeightDecrease;

    public Transform TrashPile;

    public AudioSource source;

    public AudioClip GarbageClip;

    public GameObject sparkPrefab;


    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
       
    }

    public void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Trash"))
        {
            collision.gameObject.SetActive(false);
            trashPileHeight = trashPileHeight - 1;
            TrashPile.transform.position = new Vector3(TrashPile.position.x, TrashPile.position.y - HeightDecrease, TrashPile.position.z);
            source.PlayOneShot(GarbageClip);
            Instantiate(sparkPrefab);
        }
    }

   
       
}
