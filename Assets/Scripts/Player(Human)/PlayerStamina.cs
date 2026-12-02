using UnityEngine;

public class PlayerStamina : MonoBehaviour
{
    [SerializeField] private FirstPersonController controller;
    [SerializeField] private PlayerInteractor interactor;
    [SerializeField] private float maxStamina = 100f;
    [SerializeField] private float drainPerSecond = 20f;
    [SerializeField] private float regenPerSecond = 15f;
    [SerializeField] private float regenDelay = 1f;
    [SerializeField] private float minToResumeSprint = 20f;

    public float Normalized => Current / maxStamina;
    public float Current { get; private set; }

    private float regenTimer;
    private bool exhausted;

    private void Awake() => Current = maxStamina;

    private void Update()
    {
        if (controller.IsSprinting)
        {
            float weight = interactor.Held != null ? interactor.Held.weight : 0f;
            Current -= drainPerSecond * (1f + weight * 0.05f) * Time.deltaTime;
            regenTimer = regenDelay;
        }
        else if ((regenTimer -= Time.deltaTime) <= 0f)
        {
            Current += regenPerSecond * Time.deltaTime;
        }

        Current = Mathf.Clamp(Current, 0f, maxStamina);

        if (Current <= 0f) exhausted = true;
        else if (exhausted && Current >= minToResumeSprint) exhausted = false;

        controller.CanSprint = !exhausted;
    }
}