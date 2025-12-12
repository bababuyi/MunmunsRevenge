using UnityEngine;
using TMPro;
using UnityEngine.Events;

public class ButtonCounter : MonoBehaviour
{
    public int buttonPressCount = 0;
    public TMP_Text counterText;
    public UnityEvent onButtonTwelvePressed;

    private bool canPressButton = true;

    void Start()
    {
        if (counterText) counterText.gameObject.SetActive(false);
    }

    void Update()
    {
        // Keep old keyboard-based increment if desired
        if (Input.GetKeyDown(KeyCode.E) && canPressButton)
        {
            buttonPressCount++;
            UpdateCounterUI();
            CheckCounter();
            canPressButton = false;
            Invoke(nameof(ResetPress), 0.25f);
        }
    }

    void ResetPress() => canPressButton = true;

    void UpdateCounterUI()
    {
        if (counterText) counterText.text = "Buttons Pressed: " + buttonPressCount;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Button") && canPressButton)
        {
            buttonPressCount++;
            UpdateCounterUI();
            CheckCounter();
            canPressButton = false;
            Invoke(nameof(ResetPress), 0.25f);
        }
    }

    void CheckCounter()
    {
        if (buttonPressCount >= 12)
        {
            onButtonTwelvePressed?.Invoke();
            if (counterText) counterText.gameObject.SetActive(false);
        }
    }
}
