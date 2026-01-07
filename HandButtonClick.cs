using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Hands;

public class HandButtonClick : MonoBehaviour
{
    [SerializeField] private Button button;

    public XRHandTrackingEvents leftHandTracking;
    public XRHandTrackingEvents rightHandTracking;

    public CanvasGroup canvasGroup;

    private float buttonCooldown = 0.5f;
    private float currentCooldown;

    private int left_layer;
    private int right_layer;

    private void Start()
    {
        currentCooldown = buttonCooldown;

        if (button == null) 
        {
            // Get parent button
            button = gameObject.GetComponentInParent<Button>();
        }

        if (leftHandTracking == null) 
        {
            leftHandTracking = GameObject.Find("Left Hand Tracking").GetComponent<XRHandTrackingEvents>();
        }

        if (rightHandTracking == null)
        {
            rightHandTracking = GameObject.Find("Right Hand Tracking").GetComponent<XRHandTrackingEvents>();
        }

        if (canvasGroup == null) 
        {
            canvasGroup = GameObject.Find("UI").GetComponentInChildren<CanvasGroup>();
        }

        left_layer = LayerMask.NameToLayer("LeftHand");
        right_layer = LayerMask.NameToLayer("RightHand");

    }

    private void Update()
    {
        currentCooldown += Time.deltaTime;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!canvasGroup.interactable)
            return;

        if (currentCooldown < buttonCooldown)
            return;

        if (other.gameObject.layer == left_layer && !leftHandTracking.handIsTracked)
            return;
        else if (other.gameObject.layer == right_layer && !rightHandTracking.handIsTracked)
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
