using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

/* Class used specifically in the SensoryRoom application to encode a message
 
 Represents things like:
 a) "set button 2's property "clicked" to true"
 b) "set dropdown 0's current value to 1"
 */
[Serializable]
public class UpdateMessage
{
	// What type of UI component? [button/bropdown/etc]
	public string type;

	// Which specific element in the scene of that type? [0/1/2/...]
	public string element;

	// What property of that UI element is to be modified? [clicked/value/selected/etc]
	public string property;

	// To what value is the value of the UI element being updated to? [true/false/2/3/"hello"/etc]
	public string value;
}

public class UIState : MonoBehaviour
{
	public Connection connection;

	public Button button1;
	public TMP_Dropdown dropdown1;

	[Header("Sound")]
	public Button[] soundButtons;
	public Button[] soundVolumeButtons;
	public Sprite volumeActiveSprite;
	public Sprite volumeInactiveSprite;

	public Sprite activeSprite;
	public Sprite inactiveSprite;

	private bool[] activeButtons;

	[Header("Light")]
	public Button[] lightIntensityButtons;

	public static bool applyingFromNetwork = false;

	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Start()
	{
		activeButtons = new bool[soundButtons.Length];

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

			soundButtons[i].onClick.AddListener(() => 
			{
				// Disable all other buttons
				for (int j = 0; j < soundButtons.Length; ++j) 
				{
					if (j != button_index && activeButtons[j]) 
					{
						activeButtons[j] = false;
						soundButtons[j].GetComponent<Image>().sprite = inactiveSprite;
					}
				}

				// Toggle this button
				activeButtons[button_index] = !activeButtons[button_index];
				if (activeButtons[button_index])
					soundButtons[button_index].GetComponent<Image>().sprite = activeSprite;
				else
					soundButtons[button_index].GetComponent<Image>().sprite = inactiveSprite;
			});
		}

		for (int i = 0; i < soundVolumeButtons.Length; ++i)
		{
			// To capture the specific value of i instead of the i variable
			int button_index = i;
			soundVolumeButtons[i].onClick.AddListener(() =>
			{
				if (applyingFromNetwork)
					return;
				SendUpdate("volume", button_index.ToString(), "click", "true");
			});

			soundVolumeButtons[i].onClick.AddListener(() =>
			{
				// Button 0 is the 'mute' button, with a different image that never changes
				for (int j = 1; j < soundVolumeButtons.Length; ++j) 
				{
					if (j <= button_index)
						soundVolumeButtons[j].gameObject.GetComponent<Image>().sprite = volumeActiveSprite; 
					else 
						soundVolumeButtons[j].gameObject.GetComponent<Image>().sprite = volumeInactiveSprite;
				}
			});
		}

		for (int i = 0; i < lightIntensityButtons.Length; ++i)
		{
			// To capture the specific value of i instead of the i variable
			int button_index = i;
			lightIntensityButtons[i].onClick.AddListener(() =>
			{
				if (applyingFromNetwork)
					return;
				SendUpdate("intensity", button_index.ToString(), "click", "true");
			});

			lightIntensityButtons[i].onClick.AddListener(() =>
			{
				// Button 0 is the 'no light' button, with a different image that never changes
				for (int j = 1; j < lightIntensityButtons.Length; ++j)
				{
					if (j <= button_index)
						lightIntensityButtons[j].gameObject.GetComponent<Image>().sprite = volumeActiveSprite;
					else
						lightIntensityButtons[j].gameObject.GetComponent<Image>().sprite = volumeInactiveSprite;
				}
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

	// Function to just encapsulate converting to a class
	void SendUpdate(string type, string element, string property, string value)
	{
		UpdateMessage msg = new();
		msg.type = type;
		msg.element = element;
		msg.property = property;
		msg.value = value;
		connection.Send(JsonUtility.ToJson(msg));
	}

	void Update()
    {
		if (connection.messageQueue.TryDequeue(out var update))
		{
			applyingFromNetwork = true;
			UpdateMessage updateMessage = JsonUtility.FromJson<UpdateMessage>(update);

			// Process update
			switch (updateMessage.type) 
			{
				case "button":
					ManageButtonChange(updateMessage);
					break;
				case "sound":
					ManageSoundButton(updateMessage);
					break;
				case "volume":
					ManageVolumeButton(updateMessage);
					break;
				case "intensity":
					ManageLightIntensityButton(updateMessage);
					break;
				case "dropdown":
					ManageDropdownChange(updateMessage);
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

	void ManageVolumeButton(UpdateMessage msg)
	{
		int element = int.Parse(msg.element);
		soundVolumeButtons[element].onClick.Invoke();
	}

	void ManageLightIntensityButton(UpdateMessage msg)
	{
		int element = int.Parse(msg.element);
		lightIntensityButtons[element].onClick.Invoke();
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
