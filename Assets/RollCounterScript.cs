using System.Collections;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.PlayerLoop;
using UnityEngine.UI;

public class RollCounterScript : MonoBehaviour
{
     [Header("- Popup variables -")]
    [SerializeField] private Animator popUPAnimator;
    [SerializeField] private TMP_Text popUPText;
    [SerializeField] private float popUpTime = 0.5f;
    [SerializeField] private AudioClip popUpClip;
    [SerializeField] private Image popUpBackgrnd;

    [Header("- RollCounter variables -")]
    [SerializeField] private TMP_Text counterText;
    [SerializeField] private float rollTime = 1f;
    [SerializeField] private AudioClip tickClip;
    
    private float displayedValue;
    private float lastValue;
    private float currentValue;
    private float targetValue;

    private Coroutine rollRoutine;
    private WaitForSeconds popUPDelay;

    private AudioSource audioSource;

    private void OnEnable()
    {
        GameEvents.OnPlaceLoot += AddValue;
        GameEvents.OnRemoveLoot += RemoveValue;
    }

    private void OnDisable()
    {
        GameEvents.OnPlaceLoot -= AddValue;
        GameEvents.OnRemoveLoot -= RemoveValue;
    }

    void Awake()
    {
        popUPDelay = new WaitForSeconds(popUpTime);
        audioSource = GetComponent<AudioSource>();
    }

    public void AddValue(ItemData data)
    {
        //Debug.Log("RollCounter Addvalue = " + data.value);
        ValuePopUp(data, true);
        SetTarget(targetValue + data.value);
    }

    public void RemoveValue(ItemData data)
    {
        //Debug.Log("RollCounter RemoveValue = " + data.value);
        ValuePopUp(data, false);
        SetTarget(targetValue - data.value);
    }

    private void ValuePopUp(ItemData data, bool isAdded)
    {
        if (!isAdded)
        {
            popUPText.text = "- " + data.value.ToString();
            popUpBackgrnd.color = Color.darkRed;
            popUPText.color = Color.white;
        }
        else
        {
            popUPText.text = "+ " + data.value.ToString();
            popUpBackgrnd.color = data.color;
            popUPText.color = Color.black;
        }

        Debug.Log("Start popup");
        popUPAnimator.SetTrigger("PlayPopUp");

        //if (popUpClip != null)
        //{
        //    audioSource.clip = popUpClip;
        //    audioSource.Play();
        //}
    }

    private void SetTarget(float newTarget)
    {
        targetValue = newTarget;

        // check if rollroutine is already running, if so stop it and start from Displayedvalue
        if (rollRoutine != null)
            StopCoroutine(rollRoutine);

        rollRoutine = StartCoroutine(RollTo(targetValue));
    }
   
    private IEnumerator RollTo(float target)
    {
        //eerst wachten tot animatie over is
        Debug.Log("Start delay");
        yield return popUPDelay;
        Debug.Log("End Delay");


        float start = displayedValue;
        float timer = 0f;

        displayedValue++;

        while (timer < rollTime)
        {
            timer += Time.deltaTime;
            displayedValue = Mathf.Lerp(start, target, timer / rollTime);
            currentValue = Mathf.RoundToInt(displayedValue);

            if (currentValue > lastValue)
            {
                counterText.text = currentValue.ToString();
                // audio straks eigen functie om te verkomen dat het gaat clippen enzo
                audioSource.clip = tickClip;
                audioSource.Play();
                lastValue = currentValue;
            }

            yield return null;  
        }

        lastValue = 0;
        displayedValue = target;
        counterText.text = Mathf.RoundToInt(target).ToString();
        rollRoutine = null;
    }
}
