using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHUD : MonoBehaviour
{
    [SerializeField] private PlayerInteractor interactor;
    [SerializeField] private PlayerStamina stamina;
    [SerializeField] private TextMeshProUGUI promptText;
    [SerializeField] private Image staminaFill;   // Image type = Filled, Horizontal

    private void Update()
    {
        promptText.text = interactor.CurrentPrompt;
        if (interactor.Held != null && string.IsNullOrEmpty(promptText.text))
            promptText.text = $"Carrying {interactor.Held.packageId} (G drop, Click throw)";

        staminaFill.fillAmount = stamina.Normalized;
    }
}