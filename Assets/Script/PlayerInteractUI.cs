using UnityEngine;
using TMPro;

public class PlayerInteractUI : MonoBehaviour
{
    [SerializeField] private GameObject container;
    [SerializeField] private PlayerInteract playerInteract;
    [SerializeField] private TextMeshProUGUI text;

    void Update()
    {
        var bi = playerInteract.GetNearestInteractable();
        if (bi != null)
        {
            container.SetActive(true);
            text.text = bi.GetInteractText();
        }
        else
        {
            container.SetActive(false);
        }
    }
}
