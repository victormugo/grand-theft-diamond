using UnityEngine;
using System.Collections;

public class ActualizarValoresGameOver : MonoBehaviour {

	public TextMesh total;
	public TextMesh record;
	public TextMesh diamantesTotal;
	public Puntuacion puntuacion;
	
	// Use this for initialization
	void Start () {
		
	}
	
	// Update is called once per frame
	void Update () {
		
	}
	
	void OnEnable(){
		total.text = puntuacion.puntuacion.ToString();
		record.text = EstadoJuego.estadoJuego.puntuacionMaxima.ToString();

		EstadoJuego.estadoJuego.numeroDiamantes += puntuacion.puntuacion2;

		diamantesTotal.text = EstadoJuego.estadoJuego.numeroDiamantes.ToString();

		EstadoJuego.estadoJuego.Guardar();
	}
}
