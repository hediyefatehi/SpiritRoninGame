using UnityEngine;
using System;

public class TapsellManager : MonoBehaviour
{
    public static TapsellManager Instance;
    private string zoneId = "YOUR_TAPSELL_ZONE_ID"; // شناسه فرضی

    void Awake() { Instance = this; }

    // وقتی کاربر روی دکمه Ad کلیک میکنه
    public void ShowRewardedAd()
    {
        Debug.Log("Tapsell: Requesting Ad for Zone: " + zoneId);
        
        // شبیه‌سازی وضعیت بارگذاری تبلیغ
        // در واقعیت اینجا Tapsell.showAd فراخوانی می‌شi
        FakeTapsellCallback(true); 
    }

    private void FakeTapsellCallback(bool completed)
    {
        if (completed)
        {
            GameOverManager gom = FindObjectOfType<GameOverManager>();
            if (gom != null)
            {
                gom.RevivePlayer();
            }
        }

    }
}