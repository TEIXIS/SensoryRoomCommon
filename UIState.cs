using UnityEngine;
using UnityEngine.UI;

public class UIState : MonoBehaviour
{
	public Connection connection;

	public Button button1;

	public static bool applyingFromNetwork = false;

	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Start()
	{
		// TODO: do this for all buttons on an array when adding more buttons
		button1.onClick.AddListener(() => 
		{
			if (applyingFromNetwork)
				return;
			SendUpdate("button", "1", "click", "true"); 
		});
	}

	void SendUpdate(string type, string element, string property, string value)
	{
		UpdateMessage msg = new();
		msg.type = type;
		msg.element = element;
		msg.property = property;
		msg.value = value;
		connection.Send(JsonUtility.ToJson(msg));
	}

	// Update is called once per frame
	void Update()
    {
		if (connection.messageQueue.TryDequeue(out var update))
		{
			applyingFromNetwork = true;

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

			applyingFromNetwork = false;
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
