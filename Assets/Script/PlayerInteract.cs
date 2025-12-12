using UnityEngine;

public class PlayerInteract : MonoBehaviour
{
    public float interactRange = 2f;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            Collider[] cols = Physics.OverlapSphere(transform.position, interactRange);
            foreach (var c in cols)
            {
                if (c.TryGetComponent(out ButtonInteractable bi))
                {
                    bi.Interact();
                }
            }
        }
    }

    public ButtonInteractable GetNearestInteractable()
    {
        Collider[] cols = Physics.OverlapSphere(transform.position, interactRange);
        ButtonInteractable best = null;
        float bestDist = float.MaxValue;
        foreach (var c in cols)
        {
            if (c.TryGetComponent(out ButtonInteractable bi))
            {
                float d = Vector3.Distance(transform.position, c.transform.position);
                if (d < bestDist) { bestDist = d; best = bi; }
            }
        }
        return best;
    }
}
