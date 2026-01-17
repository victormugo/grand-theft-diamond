using UnityEngine;
using System.Collections;

public class ActualizarValoresDiamantesTotal : MonoBehaviour {

	public TextMesh diamantesTotal;

	void Awake(){

	}

	// Use this for initialization
	void Start () {

		diamantesTotal.text = EstadoJuego.estadoJuego.numeroDiamantes.ToString();
		Debug.Log ("diamantesTotal: "+diamantesTotal.text);
	}
	
	// Update is called once per frame
	void Update () {
	}
}
