using UnityEngine;
using TMPro;

public class ButtonInteractable : MonoBehaviour
{
    [SerializeField] private string interactText = "Press E";
    public TMP_Text counterText;

    public void Interact()
    {
        if (counterText != null)
            counterText.gameObject.SetActive(true);
    }

    public string GetInteractText() => interactText;
}
