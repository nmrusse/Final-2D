using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class HUD : MonoBehaviour
{
    [SerializeField] private Transform _checklistParent;
    [SerializeField] private ChecklistItemUI _checklistItemPrefab;
    [SerializeField] private TMP_Text _commonPointsText;
    [SerializeField] private TMP_Text _uncommonPointsText;
    [SerializeField] private TMP_Text _rarePointsText;
    [SerializeField] private TMP_Text _timerText;
    // Add member variables for all of the Text you'll need to update.

    private List<ChecklistItemUI> _checklistItems;

    // ------------------------------------------------------------------------
    public void SetRequiredItems (List<GameObject> items)
    {
        _checklistItems = new List<ChecklistItemUI>();

        foreach (GameObject item in items)
        {
            ChecklistItemUI checklistItem = Instantiate(_checklistItemPrefab);

            checklistItem.transform.SetParent(_checklistParent, false);

            checklistItem.SetItem(item);

            _checklistItems.Add(checklistItem);
}
        // For every entry in 'items',
        //      create a new ChecklistItemUI GameObject.
        // Set its parent to _checklistParent.
        // Use the correct method in ChecklistItemUI to setup its required item.
        
    }

    // ------------------------------------------------------------------------
    public void KickedItem(GameObject item)
    {
        foreach (ChecklistItemUI checklistItem in _checklistItems)
        {   
            if (checklistItem._requiredItem == item)
            {
                checklistItem.FoundItem();
            }
        }
        // Find the ChecklistItem in _checklistItems whose required item is the
        //      'item' input for this method.
        // Tell that item we found it!
    }

    // ------------------------------------------------------------------------
    public void UpdatePointsText (int commonPoints, int uncommonPoints, int rarePoints)
    {
        _commonPointsText.text = commonPoints.ToString();
        _uncommonPointsText.text = uncommonPoints.ToString();
        _rarePointsText.text = rarePoints.ToString();
    }
    

    // ------------------------------------------------------------------------
    public void UpdateTimerText (float timeLeft)
    {
        _timerText.text = timeLeft.ToString("F1");
        // Update the timer text.
    }
}