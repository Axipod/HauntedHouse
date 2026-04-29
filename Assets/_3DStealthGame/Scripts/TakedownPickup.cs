using UnityEngine;

public class TakedownPickup : MonoBehaviour
{
    public int chargeAmount = 1;
    private bool collected = false;

    void OnTriggerEnter(Collider other)
    {
        if (collected) return;

        PlayerInventory inventory = other.GetComponent<PlayerInventory>();

        if (inventory != null)
        {
            collected = true;

            inventory.AddCharge(chargeAmount);

            Destroy(gameObject);
        }
    }
}