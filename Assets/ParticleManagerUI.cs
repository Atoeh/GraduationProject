using UnityEngine;

public class ParticleManagerUI : MonoBehaviour
{
    //[SerializeField] private AudioClip[] placeClipArray;
    
    private GameObject particlePrefab;
    private GameObject particle;

 
    private void OnEnable()
    {
        GameEvents.OnPickUpLoot += SpawnPickUPParticle;
        GameEvents.OnPlaceLoot += SpawnPlaceParticle;
        GameEvents.OnDeleteLoot += SpawnDeleteParticle;
    }

    private void OnDisable()
    {
        GameEvents.OnPickUpLoot += SpawnPickUPParticle;
        GameEvents.OnPlaceLoot += SpawnPlaceParticle;
        GameEvents.OnDeleteLoot += SpawnDeleteParticle;
    }

    private void SpawnPickUPParticle(ItemData data)
    {
        Debug.Log("Spawn bullshit");
        AudioSource audioSource = GetComponent<AudioSource>();
        audioSource.PlayOneShot(data.pickUpClip);

        if (particle == null)
            DestroyParticle();

        particlePrefab = data.pickUpParticle;
        Vector2 mousePosition = Input.mousePosition;
        particle = Instantiate(particlePrefab, mousePosition , Quaternion.identity, transform);
    }

    private void SpawnPlaceParticle(ItemData data)
    {
        Debug.Log("Spawn bullshit");
        AudioSource audioSource = GetComponent<AudioSource>();
        audioSource.PlayOneShot(data.pickUpClip);

        if (particle == null)
            DestroyParticle();

        particlePrefab = data.pickUpParticle;
        Vector2 mousePosition = Input.mousePosition;
        particle = Instantiate(particlePrefab, mousePosition, Quaternion.identity, transform);
    }

    private void SpawnDeleteParticle(ItemData data)
    {
        if (particle == null)
            DestroyParticle();

        particlePrefab = data.destroyParticle;
        Vector2 mousePosition = Input.mousePosition;
        particle = Instantiate(particlePrefab, mousePosition, Quaternion.identity, transform);
    }

    private void DestroyParticle()
    {
        Destroy(particle);
    }

}
