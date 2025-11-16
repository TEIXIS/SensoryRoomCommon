using System.Collections.Concurrent;
using UnityEngine;
using UnityEngine.UI;

public class DisplayServers : MonoBehaviour
{
    public LANDiscovery lanDiscovery;
	public Connection connection;

	// UI panel where found servers will be displayed.
	public Transform contentPanel;

	// One of these will be put into contentPanel for each different server available.
	public GameObject optionButton;

	// Ad-hoc UI manager, only used to navigate to my main panel when a server device is selected.
	public UIManager uiManager;


	private float timer;
	private float maxTime = 1;

	public void Update()
	{
		// Periodically remake the menu
		timer += Time.deltaTime;
		if (timer > maxTime)
		{
			timer = 0;
			FillPanel(lanDiscovery.discoveredServers);
		}
	}

	void FillPanel(ConcurrentDictionary<string, string> servers) 
	{
		// Remake the menu, definitely not the cleanest option but simpler
		
		// 1: Clean
		foreach (Transform t in contentPanel)
			Destroy(t.gameObject);

		// 2: Make
		foreach (var kv in lanDiscovery.discoveredServers)
		{
			GameObject button = Instantiate(optionButton, contentPanel);
			button.GetComponentInChildren<TMPro.TextMeshProUGUI>().text = kv.Key;
			string ipAddress = kv.Value;

			button.GetComponent<Button>().onClick.AddListener(() => 
			{
				// Exit this menu if connected
				if (connection.ConnectToServer(ipAddress))
					uiManager.GoToMainCanvas();
			});
		}
	}
}
