using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    public int takedownCharges = 0;

    public void AddCharge(int amount)
    {
        takedownCharges += amount;
    }

    public bool CanUseTakedown()
    {
        return takedownCharges > 0;
    }

    public void UseCharge()
    {
        takedownCharges = Mathf.Max(0, takedownCharges - 1);
    }
}