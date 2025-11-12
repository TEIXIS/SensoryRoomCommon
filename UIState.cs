using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIState : MonoBehaviour
{
	public Connection connection;

	public Button button1;
	public TMP_Dropdown dropdown1;

	public Button[] soundButtons;

	public static bool applyingFromNetwork = false;

	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Start()
	{
		for (int i = 0; i < soundButtons.Length; ++i) 
		{
			// To capture the specific value of i instead of the i variable
			int button_index = i;
			soundButtons[i].onClick.AddListener(() =>
			{
				if (applyingFromNetwork)
					return;
				SendUpdate("sound", button_index.ToString(), "click", "true");
			});
		}

		// TODO: do this for all buttons on an array when adding more buttons
		button1.onClick.AddListener(() => 
		{
			if (applyingFromNetwork)
				return;
			SendUpdate("button", "1", "click", "true"); 
		});
		dropdown1.onValueChanged.AddListener((int value) =>
		{
			if (applyingFromNetwork)
				return;
			SendUpdate("dropdown", "1", "value", value.ToString());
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
				case "sound":
					ManageSoundButton(update);
					break;
				case "dropdown":
					ManageDropdownChange(update);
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

	void ManageSoundButton(UpdateMessage msg) 
	{
		int element = int.Parse(msg.element);
		soundButtons[element].onClick.Invoke();
	}

	void ManageDropdownChange(UpdateMessage msg)
	{
		switch (msg.element)
		{
			case "1":
				ManageDropdownChangeProperty(msg, dropdown1);
				break;
		}
	}

	void ManageDropdownChangeProperty(UpdateMessage msg, TMP_Dropdown dropdown)
	{
		switch (msg.property)
		{
			case "value":
				dropdown.value = int.Parse(msg.value);
				dropdown.onValueChanged.Invoke(int.Parse(msg.value));
				dropdown.RefreshShownValue();
				break;
		}
	}
}
