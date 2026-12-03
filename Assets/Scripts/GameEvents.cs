using System;
using Unity.VisualScripting;
using UnityEngine;

public static class GameEvents
{
    //should change the name of this dogwash to onMOve bcs that is the damm thing that happens
    public static event Action OnToggleMoveUI;
    public static event Action<float> OnInventoryUpdated; //Misschien ook een array erbij voor uitbreiding met item list?
    public static event Action<float> OnChangeDarkness;
    public static event Action<float> OnQuotaSet;

    public static event Action<ItemData> OnPickUpLoot;
    public static event Action<ItemData> OnPlaceLoot;
    public static event Action<ItemData> OnRemoveLoot;
    public static event Action<ItemData> OnDeleteLoot;



    //public static event Action OnDropLoot;
    public static event Action OnNoLoot;
    public static event Action OnQuotaHit;
    public static event Action OnQuotaLost;

    public static event Action OnNPCPickedup;

    public static event Action OnNewSceneLoaded;

    public static event Action OnTimerPause;
    public static event Action OnExitLevel; // wat doel hier ook alweer van
    public static event Action OnTimerRanOut; //change name to game over?
    public static event Action OnLeaveGame;

    public static void ToggleMoveUI()
    {
        OnToggleMoveUI?.Invoke();
    }

    public static void InventoryUpdated(float value)
    {
        OnInventoryUpdated?.Invoke(value);
    }

    public static void ChangeDarkness(float value)
    {
        OnChangeDarkness?.Invoke(value);
    }

    public static void PickUpLoot(ItemData itemData)
    {
        OnPickUpLoot?.Invoke(itemData);
    }

    public static void PlaceLoot(ItemData itemData)
    {
        OnPlaceLoot?.Invoke(itemData);
    }

    public static void RemoveLoot(ItemData itemData)
    {
        OnRemoveLoot?.Invoke(itemData);
    }

    public static void DeleteLoot(ItemData itemData)
    {
        OnDeleteLoot?.Invoke(itemData);
    }

    //public static void DropLoot()
    //{
    //    OnDropLoot?.Invoke();
    //}

    public static void NoLoot()
    {
        OnNoLoot?.Invoke();
    }

    public static void QuotaSet(float value)
    {
        OnQuotaSet?.Invoke(value);
    }

    public static void QuotaHit()
    {
        OnQuotaHit?.Invoke();
    }

    public static void QuotaLost()
    {
        OnQuotaLost?.Invoke();
    }

    public static void NPCPickedUp()
    {
        OnNPCPickedup?.Invoke();
    }

    public static void NewSceneLoaded()
    {
        OnNewSceneLoaded?.Invoke();
    }

    public static void TimerPause()
    {
        Debug.Log("Event TimerPause Called");
        OnTimerPause?.Invoke();
    }

    public static void ExitLevel()
    {
        OnExitLevel?.Invoke();
    }

    public static void TimerRanOut()
    {
        OnTimerRanOut?.Invoke();
    }

    public static void LeaveGame()
    {
        OnLeaveGame?.Invoke();
    }

}