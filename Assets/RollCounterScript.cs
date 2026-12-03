using System.Collections;
using TMPro;
using UnityEngine;

public class RollCounterScript : MonoBehaviour
{
     [Header("- Popup variables -")]
    [SerializeField] private Animator popUPAnimator;
    [SerializeField] private TMP_Text popUPText;
    [SerializeField] private float popUpTime = 0.5f;

    private Color popUpColor;
    private Color textColor;

    [Header("- RollCounter variables -")]
    [SerializeField] private TMP_Text counterText;
    [SerializeField] private float rollTime = 1f;
    [SerializeField] private AudioClip tickClip;
    
    private AudioSource audioSource;

    private float displayedValue;
    private float lastValue;
    private float currentValue;
    private float targetValue;
    private Coroutine rollRoutine;
    private WaitForSeconds popUPDelay;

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
        SetTarget(targetValue + data.value);
        ValuePopUp(data.value);
    }

    public void RemoveValue(ItemData data)
    {
        SetTarget(targetValue - data.value);
        ValuePopUp(data.value * -1);
    }

    private void ValuePopUp(float value)
    {
        Debug.Log("Popup of the collected value");
        //check if value is positif or negative
        //set text to ValueAdded
        //play animation of popup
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
        yield return popUPDelay;

        float start = displayedValue;
        float timer = 0f;

        while (timer < rollTime)
        {
            timer += Time.deltaTime;
            displayedValue = Mathf.Lerp(start, target, timer / rollTime);
            currentValue = Mathf.RoundToInt(displayedValue);

            if (currentValue > lastValue)
            {
                counterText.text = currentValue.ToString();
                // audio straks eigen functie om te verkomen dat het gaat clippen enzo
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
