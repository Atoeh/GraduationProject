using UnityEngine;

public class ParticleManagerUI : MonoBehaviour
{
    [SerializeField ]private AudioSource audioSource;
    //private GameObject particlePrefab;
    private GameObject particle;

    [Header("Place variables")]
    [SerializeField] private GameObject placeParticle;

    [Header("Select variables")]
    [SerializeField] private AudioClip selectClip;
    [SerializeField] private GameObject selectParticle;

    [Header("Destroy variables")]
    [SerializeField] private AudioClip destroyClip;
 
    private void OnEnable()
    {
        GameEvents.OnPickUpLoot += SpawnPickUPParticle;
        GameEvents.OnPlaceLoot += SpawnPlaceParticle;
        GameEvents.OnSelectLoot += SpawnSelectParticle;
        GameEvents.OnDeleteLoot += SpawnDeleteParticle;
    }

    private void OnDisable()
    {
        GameEvents.OnPickUpLoot -= SpawnPickUPParticle;
        GameEvents.OnPlaceLoot -= SpawnPlaceParticle; 
        GameEvents.OnSelectLoot -= SpawnSelectParticle;
        GameEvents.OnDeleteLoot -= SpawnDeleteParticle;
    }

    private void SpawnPickUPParticle(ItemData data)
    {
        if (data.itemName != "NPC")
        {
            if (audioSource == null)
                audioSource = GetComponent<AudioSource>();

            //Debug.Log("Spawn pickup bullshit");
            audioSource.PlayOneShot(data.pickUpClip);
            SpawnParticle(data.pickUpParticle);
        }
    }

    private void SpawnPlaceParticle(ItemData data)
    {
        if (data.itemName != "NPC")
        {
            //Debug.Log("Spawn place bullshit");
            audioSource.PlayOneShot(data.placeClip);
            //Debug.Log(data.placeClip.name);
            SpawnParticle(placeParticle);
        }
    }

    private void SpawnSelectParticle(ItemData data)
    {
        if (data.itemName != "NPC")
        {
            //Debug.Log("Spawn select bullshit");
            audioSource.PlayOneShot(selectClip);
            //Debug.Log(selectClip.name);
            SpawnParticle(selectParticle);
        }
    }

    private void SpawnDeleteParticle(ItemData data)
    {
        if (data.itemName != "NPC")
        {
            //Debug.Log("Destroy");
            audioSource.PlayOneShot(destroyClip);
            SpawnParticle(data.destroyParticle);
        }
    }

    private void SpawnParticle(GameObject particleObject)
    {
        Vector2 mousePosition = Input.mousePosition;
        particle = Instantiate(particleObject, mousePosition, Quaternion.identity, transform);
    }
}
