using UnityEngine;

public class ParticleManagerUI : MonoBehaviour
{
    private GameObject particlePrefab;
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
        GameEvents.OnPickUpLoot += SpawnPickUPParticle;
        GameEvents.OnPlaceLoot += SpawnPlaceParticle; 
        GameEvents.OnSelectLoot += SpawnSelectParticle;
        GameEvents.OnDeleteLoot += SpawnDeleteParticle;
    }

    private void SpawnPickUPParticle(ItemData data)
    {
        if (data.itemName != "NPC")
        {
            Debug.Log("Spawn pickup bullshit");
            AudioSource audioSource = GetComponent<AudioSource>();
            audioSource.PlayOneShot(data.pickUpClip);

            if (particle == null)
                DestroyParticle();

            particlePrefab = data.pickUpParticle;
            Vector2 mousePosition = Input.mousePosition;
            particle = Instantiate(particlePrefab, mousePosition, Quaternion.identity, transform);
        }
    }

    private void SpawnPlaceParticle(ItemData data)
    {
        if (data.itemName != "NPC")
        {
            Debug.Log("Spawn place bullshit");
            AudioSource audioSource = GetComponent<AudioSource>();
            audioSource.PlayOneShot(data.placeClip);

            if (particle == null)
                DestroyParticle();

            particlePrefab = placeParticle;
            Vector2 mousePosition = Input.mousePosition;
            particle = Instantiate(particlePrefab, mousePosition, Quaternion.identity, transform);
        }
    }

    private void SpawnSelectParticle(ItemData data)
    {
        if (data.itemName != "NPC")
        {
            Debug.Log("Spawn select bullshit");
            AudioSource audioSource = GetComponent<AudioSource>();
            audioSource.PlayOneShot(selectClip);

            if (particle == null)
                DestroyParticle();

            particlePrefab = selectParticle;
            Vector2 mousePosition = Input.mousePosition;
            particle = Instantiate(particlePrefab, mousePosition, Quaternion.identity, transform);
        }
    }

    private void SpawnDeleteParticle(ItemData data)
    {
        if (data.itemName != "NPC")
        {
            Debug.Log("Destroy");
            AudioSource audioSource = GetComponent<AudioSource>();
            audioSource.PlayOneShot(destroyClip);

            if (particle == null)
                DestroyParticle();

            particlePrefab = data.destroyParticle;
            Vector2 mousePosition = Input.mousePosition;
            particle = Instantiate(particlePrefab, mousePosition, Quaternion.identity, transform);
        }
    }

    private void DestroyParticle()
    {
        Destroy(particle);
    }

}
