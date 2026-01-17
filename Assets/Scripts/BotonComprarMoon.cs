using UnityEngine;
using System.Collections;

public class BotonComprarMoon : MonoBehaviour {

	// Use this for initialization
	void Start () {
	
	}
	
	// Update is called once per frame
	void Update () {
	
	}

	void OnMouseDown() {
		if (EstadoJuego.estadoJuego.numeroDiamantes >= 7500) {
			EstadoJuego.estadoJuego.compradoMoon = true;
			EstadoJuego.estadoJuego.numeroDiamantes -= 7500;
			EstadoJuego.estadoJuego.Guardar ();
			Application.LoadLevel ("Moon");
		} else {
			//Mostrar mensaje de que aun no tiene diamantes suficientes
		}
	}
}
