using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class PlayerStamina : MonoBehaviour
{
    public float maxStamina = 100f;
    public float stamina;
    public float drain = 20f;
    public float regen = 10f;

    public Slider slider;
    public InputAction SprintAction;

    void Start()
    {
        stamina = maxStamina;
        SprintAction.Enable();
    }

    void Update()
    {
        if (SprintAction.IsPressed() && stamina > 0)
            stamina -= drain * Time.deltaTime;
        else
            stamina += regen * Time.deltaTime;

        stamina = Mathf.Clamp(stamina, 0, maxStamina);
        slider.value = stamina;
    }

    public bool CanSprint()
    {
        return stamina > 0;
    }
}