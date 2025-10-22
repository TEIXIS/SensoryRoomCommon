using UnityEngine;
using UnityEngine.UI;

public class UIState : MonoBehaviour
{
	public Connection connection;

	public Button button1;

	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
		if (connection.messageQueue.TryDequeue(out var update))
		{
			// Process action
			switch (update.type) 
			{
				case "button":
					ManageButtonChange(update);
					break;
				default:
					Debug.LogError("Unrecognized option.");
					break;
			}
		}
	}

	void ManageButtonChange(UpdateMessage msg) 
	{
		switch (msg.element) 
		{
			case "1":
				ManageButtonChangeProperty(msg, button1);
				break;
		}
	}

	void ManageButtonChangeProperty(UpdateMessage msg, Button button)
	{
		switch (msg.property) 
		{
			case "click":
				if (msg.value.Equals("true")) 
				{
					button.onClick.Invoke();
				}
				break;
		}
	}
}
