using UnityEngine;

public class SelectionManager : MonoBehaviour
{
    public ItemInfoPanel infoPanel;
    private SelectableItem lastSelected;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
            HandleClick();
    }

    void HandleClick()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit))
        {
            Debug.Log($"Clicked on: {hit.transform.name}");
            SelectableItem item = hit.transform.GetComponent<SelectableItem>();

            if (item != null && item.itemData != null)
            {
                if (lastSelected == item)
                {
                    infoPanel.HidePanel();
                    lastSelected = null;
                    return;
                }

                lastSelected = item;
                infoPanel.ShowItem(item.itemData);
            }
            else
            {
                infoPanel.HidePanel();
                lastSelected = null;
            }
        }
        else
        {
            infoPanel.HidePanel();
            lastSelected = null;
        }
    }
}
