using UnityEngine;
using static UnityEngine.UIElements.UxmlAttributeDescription;

public class State : MonoBehaviour
{
	public GameObject cube;

	public Material materialA;
	public Material materialB;
	private bool useA = true;

	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

	public void ChangeColorCube()
	{
		if (useA)
			cube.GetComponent<MeshRenderer>().material = materialA;
		else
			cube.GetComponent<MeshRenderer>().material = materialB;
		useA = !useA;
	}
}
