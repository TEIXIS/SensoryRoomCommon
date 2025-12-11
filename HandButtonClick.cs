using UnityEngine;
using UnityEngine.UI;

public class HandButtonClick : MonoBehaviour
{
    [SerializeField] private Button button;

    private float buttonCooldown = 0.5f;
    private float currentCooldown;

    private void Start()
    {
        currentCooldown = buttonCooldown;

        if (button == null) 
        {
            // Get parent button
            button = gameObject.GetComponentInParent<Button>();
        }
    }

    private void Update()
    {
        currentCooldown += Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (currentCooldown < buttonCooldown)
            return;

        button.onClick.Invoke();
    }

    private void OnTriggerExit(Collider other)
    {
        // Add some cooldown 
        if (currentCooldown >= buttonCooldown)
            currentCooldown = 0.0f;
    }
}
