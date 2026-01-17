using UnityEngine;
using System.Collections;

public class BotonCancelarCompraMoon : MonoBehaviour {

	public GameObject camarabuyDiamonds;

	// Use this for initialization
	void Start () {
	
	}
	
	// Update is called once per frame
	void Update () {
	
	}

	void OnMouseDown() {
		camarabuyDiamonds.SetActive(false);
		Application.LoadLevel ("scenas");
	}
}
