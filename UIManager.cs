using UnityEngine;

public class UIManager : MonoBehaviour
{
    public GameObject mainCanvas;
    public GameObject lightCanvas;
    public GameObject soundCanvas;
    public GameObject environmentCanvas;

	private void Start()
	{
        GoToMainCanvas();
	}

	public void ShowCanvas(GameObject canvas) 
    {
        mainCanvas.SetActive(false);
		lightCanvas.SetActive(false);
		soundCanvas.SetActive(false);
		environmentCanvas.SetActive(false);
    
		canvas.SetActive(true);
    }

    public void GoToMainCanvas() => ShowCanvas(mainCanvas);
    public void GoToLightCanvas() => ShowCanvas(lightCanvas);
    public void GoToSoundCanvas() => ShowCanvas(soundCanvas);
    public void GoToEnvironmentCanvas() => ShowCanvas(environmentCanvas);
}
