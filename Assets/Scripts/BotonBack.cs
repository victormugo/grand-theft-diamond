using UnityEngine;
using System.Collections;

public class BotonBack : MonoBehaviour {

	// Use this for initialization
	void Start () {
		
	}
	
	// Update is called once per frame
	void Update () {
		
	}
	
	void OnMouseDown(){
		Application.LoadLevel ("Menu");
	}
}
