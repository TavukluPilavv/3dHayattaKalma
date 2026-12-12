using UnityEngine;
using UnityEngine.UI;

public class SurvivalHUD : MonoBehaviour
{
    [SerializeField] GameObject inventoryPanel;
    [SerializeField] Slider fishingTimingBar;
    [SerializeField] FishingLoot fishing;

    public void ToggleInventory()
    {
        if (inventoryPanel) inventoryPanel.SetActive(!inventoryPanel.activeSelf);
    }

    public void CastLine()
    {
        if (fishing) fishing.CastFishingLine();
    }

    public void CollectLoot()
    {
        if (fishing) fishing.Collect();
    }

    void Update()
    {
        if (fishingTimingBar && fishing)
            fishingTimingBar.gameObject.SetActive(fishing.IsReadyToCollect);
    }
}
