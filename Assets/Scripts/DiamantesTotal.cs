using UnityEngine;
using System.Collections;

public class DiamantesTotal : MonoBehaviour {

	public TextMesh diamantesTotal;

	// Use this for initialization
	void Start () {
		diamantesTotal.text = EstadoJuego.estadoJuego.numeroDiamantes.ToString();
	}
	
	// Update is called once per frame
	void Update () {
	
	}
}
