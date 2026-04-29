using UnityEngine;
using UnityEngine.InputSystem;

public class Takedown : MonoBehaviour
{
    public Transform player;
    public GameObject promptUI;
    public InputAction takedownAction;

    public float range = 3f;

    public PlayerInventory inventory;

    void Start()
    {
        takedownAction.Enable();
        promptUI.SetActive(false);
    }

    void Update()
    {
        if (player == null || inventory == null)
        {
            promptUI.SetActive(false);
            return;
        }

        bool inRange = Vector3.Distance(player.position, transform.position) <= range;
        bool behind = IsBehind();
        bool hasCharge = inventory.CanUseTakedown();

        bool canTakedown = inRange && behind && hasCharge;

        promptUI.SetActive(canTakedown);

        if (canTakedown && takedownAction.WasPressedThisFrame())
        {
            inventory.UseCharge();
            Destroy(gameObject);
        }
    }

    bool IsBehind()
    {
        Vector3 toPlayer = player.position - transform.position;

        toPlayer.y = 0f;

        Vector3 forward = transform.forward;
        forward.y = 0f;

        toPlayer.Normalize();
        forward.Normalize();

        float angle = Vector3.Angle(forward, toPlayer);
        return angle > 120f;
    }
}