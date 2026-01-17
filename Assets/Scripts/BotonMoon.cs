using UnityEngine;
using System.Collections;

public class BotonMoon : MonoBehaviour {

	public GameObject camarabuyDiamonds;
	public GameObject buttonBuy;

	// Use this for initialization
	void Start () {
		if (EstadoJuego.estadoJuego.numeroDiamantes < 7500) {
			//Inhabilitar boton de comprar porque no tiene suficientes diamantes.
			buttonBuy.SetActive (false);
		} else {
			buttonBuy.SetActive (true);
		}
	}
	
	// Update is called once per frame
	void Update () {
	
	}

	void OnMouseDown(){
		if (!EstadoJuego.estadoJuego.compradoMoon) {
			camarabuyDiamonds.SetActive(true);
		} else {
			Application.LoadLevel ("Moon");
		}
	}
}
