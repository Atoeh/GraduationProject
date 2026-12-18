using System.Threading;
using UnityEngine;

public class AudioPickUpScript : MonoBehaviour
{
    //AudioSource source;
    //public AudioClip placeAudio;
    //public AudioClip countAudio;

    //private void OnEnable()
    //{
    //    GameEvents.OnPickUpLoot += PickUpAudio;
    //}

    //private void OnDisable()
    //{
        
    //}

    //private void Start()
    //{
    //    source = GetComponent<AudioSource>();
    //}

    //private void PickUpAudio(ItemData itemData)
    //{ 
    //    source.clip = itemData.pickUpClip;
    //    PlayAudio();
    //}

    //private void PlayAudio()
    //{
    //    source.Play();
    //}

    //private void PlayPlaceAudio(ItemData itemData)
    //{
    //    source.clip = itemData.placeClip;
    //    PlayAudio();
    //}

    //private void CountAudioSequence(ItemData itemData)
    //{
    //    float flatTime = .3f;
    //    float speedMod = 1.05f;

    //    //float delayTime = flatTime - (flatTime * speedMod ^ itemData.value);

    //    //idee dat de counter naar boven tikt heeft value van de huidig geplaatst object nodig
    //    // kan getrikkered worden door addvalue in Draghandler?
    //    // value komt hier binnen

    //    // coroutine waarbij om de zoveel tijd (die tijd is kleiner naarmate de value groter is) countAudio wordt afgespeeld
    //    // countAudio krijgt hogere pitch naarmate het dichterbij de
    //}

}
