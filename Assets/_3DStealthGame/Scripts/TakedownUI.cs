using UnityEngine;
using TMPro;

public class TakedownUI : MonoBehaviour
{
    public PlayerInventory inventory;
    public TMP_Text text;

    void Update()
    {
        if (inventory == null) return;

        text.text = "Charges: " + inventory.takedownCharges;
    }
}