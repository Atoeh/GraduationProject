using System.Collections;
using System.Runtime.CompilerServices;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.PlayerLoop;
using UnityEngine.UI;

public class RollCounterScript : MonoBehaviour
{
    [Header("- Popup variables -")]
    [SerializeField] private Animator popUPAnimator;
    [SerializeField] private TMP_Text popUPText;
    [SerializeField] private float particleTime = 0.3f;
    [SerializeField] private float popUpTime = 0.5f;
    [SerializeField] private AudioClip popUpClip;
    [SerializeField] private Image popUpBackgrnd;

    [Header("- RollCounter variables -")]
    [SerializeField] private TMP_Text counterText;
    [SerializeField] private float secondsPerUnit = 0.02f;
    [SerializeField] private float minRollTime = 0.3f;
    [SerializeField] private float maxRollTime = 2.3f;
    [SerializeField] private float rollTime = 1f;
    
    //clicks in rollcounter
    [SerializeField] private AudioClip tickClip;
    [SerializeField] private float minClickInterval = 0.05f;
    
    private float lastClickTime;

    //counter math variables
    private float displayedValue;
    private float lastValue;
    private float currentValue;
    private float targetValue;

    private Coroutine rollRoutine;
    private Coroutine popUpRoutine;
    private WaitForSeconds particleDelay;
    private WaitForSeconds popUPDelay;

    private AudioSource audioSource;

    private void OnEnable()
    {
        GameEvents.OnPlaceLoot += AddValue;
        GameEvents.OnSelectLoot += RemoveValue;
    }

    private void OnDisable()
    {
        GameEvents.OnPlaceLoot -= AddValue;
        GameEvents.OnSelectLoot -= RemoveValue;
    }

    void Awake()
    {
        popUPDelay = new WaitForSeconds(popUpTime);
        particleDelay = new WaitForSeconds(particleTime);
        audioSource = GetComponent<AudioSource>();
    }

    public void AddValue(ItemData data)
    {
        //Debug.Log("RollCounter Addvalue = " + data.value);
        //ValuePopUp(data, true);
        if (popUpRoutine != null)
            StopCoroutine(popUpRoutine);

        popUpRoutine = StartCoroutine(PopUP(data, true));
        SetTarget(targetValue + data.value);
    }

    public void RemoveValue(ItemData data)
    {
        //Debug.Log("RollCounter RemoveValue = " + data.value);
        //ValuePopUp(data, false);
        if (popUpRoutine != null)
            StopCoroutine(popUpRoutine);

        popUpRoutine = StartCoroutine(PopUP(data, false));
        SetTarget(targetValue - data.value);
    }

    private void SetTarget(float newTarget)
    {
        
        targetValue = newTarget;

        // check if rollroutine is already running, if so stop it and start from Displayedvalue
        if (rollRoutine != null)
            StopCoroutine(rollRoutine);

        rollRoutine = StartCoroutine(RollTo(targetValue));
    }

    private IEnumerator PopUP(ItemData data, bool isAdded)
    {
        if (!isAdded)
        {
            popUPText.text = "- " + data.value.ToString();
            popUpBackgrnd.color = Color.darkRed;
            popUPText.color = Color.white;
        }
        else
        {
            yield return particleDelay;

            popUPText.text = "+ " + data.value.ToString();
            popUpBackgrnd.color = data.color;
            popUPText.color = Color.black;
        }

        Debug.Log("Start popup");
        popUPAnimator.SetTrigger("PlayPopUp");
    }

    private IEnumerator RollTo(float target)
    {
        if (target > displayedValue)
            yield return particleDelay;

        //eerst wachten tot animatie over is
        yield return popUPDelay;

        float start = displayedValue;
        float distance = Mathf.Abs(target - start);
        float duration = Mathf.Clamp(distance * secondsPerUnit, minRollTime, maxRollTime);

        int lastShown = Mathf.RoundToInt(start);
        float timer = 0f;

        displayedValue++;

        while (timer < duration)
        {
            timer += Time.deltaTime;
            displayedValue = Mathf.Lerp(start, target, timer / duration);

            int shown = Mathf.RoundToInt(displayedValue);
            if (shown != lastShown)
            {
                lastShown = shown;
                counterText.text = shown.ToString();
                PlayClick();
            }
            yield return null;  
        }

        displayedValue = target;
        counterText.text = Mathf.RoundToInt(target).ToString();
        rollRoutine = null;
    }

    private void PlayClick()
    {
        if (Time.time - lastClickTime < minClickInterval) return;

        lastClickTime = Time.time;
        audioSource.PlayOneShot(tickClip);
    }
}
