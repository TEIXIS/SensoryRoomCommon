using UnityEngine;

public class VRHandMenu : MonoBehaviour
{
    public Transform hand;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (hand != null) 
        {
            gameObject.transform.position = hand.position;
        }
    }
}
