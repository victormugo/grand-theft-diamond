using UnityEngine;
using System.Collections;

public class Puntuacion : MonoBehaviour {

	private int key = 0;
	private int _puntuacion = 0;
	public int puntuacion{
		get { return _puntuacion ^ key; }
		set {
			key = Random.Range(0,int.MaxValue);
			_puntuacion = value ^ key;
		}
	}
	public TextMesh marcador;

	private int key2 = 0;
	private int _puntuacion2 = 0;
	public int puntuacion2{
		get { return _puntuacion2 ^ key2; }
		set {
			key2 = Random.Range(0,int.MaxValue);
			_puntuacion2 = value ^ key2;
		}
	}
	public TextMesh marcadorDiamantes;

	private int key3 = 0;
	private int _puntuacion3 = 0;
	public int puntuacion3{
		get { return _puntuacion3 ^ key3; }
		set {
			key3 = Random.Range(0,int.MaxValue);
			_puntuacion3 = value ^ key3;
		}
	}
	public TextMesh marcadorBates;

	// Use this for initialization
	void Start () {
		NotificationCenter.DefaultCenter().AddObserver(this, "IncrementarPuntos");
		NotificationCenter.DefaultCenter().AddObserver(this, "IncrementarMarcadorDiamantes");
		NotificationCenter.DefaultCenter().AddObserver(this, "IncrementarMarcadorBates");
		NotificationCenter.DefaultCenter().AddObserver(this, "PersonajeHaMuerto");

		ActualizarMarcador();
		ActualizarMarcadorDiamantes();
		ActualizarMarcadorBates();
	}

	void PersonajeHaMuerto(Notification notificacion) {
		if (puntuacion > EstadoJuego.estadoJuego.puntuacionMaxima) {
			EstadoJuego.estadoJuego.puntuacionMaxima = puntuacion;
			EstadoJuego.estadoJuego.Guardar ();
		}

		// Enviamos a Google Play Games la puntuacion obtenida
		Social.ReportScore(puntuacion, "CgkIkLPx8JIBEAIQBg", (bool success) => {});
		
		// Activamos las medallas correspondientes
		if(puntuacion>=500){
			Social.ReportProgress("CgkIkLPx8JIBEAIQAQ", 100.0, (bool success) => {});
		}
		if(puntuacion>=1500){
			Social.ReportProgress("CgkIkLPx8JIBEAIQAg", 100.0, (bool success) => {});
		}		
		if(puntuacion>=2000){
			Social.ReportProgress("CgkIkLPx8JIBEAIQAw", 100.0, (bool success) => {});
		}	
		if(puntuacion>=5000){
			Social.ReportProgress("CgkIkLPx8JIBEAIQBA", 100.0, (bool success) => {});
		}	
		if(puntuacion>=10000){
			Social.ReportProgress("CgkIkLPx8JIBEAIQBQ", 100.0, (bool success) => {});
		}							
	}

	void IncrementarPuntos(Notification notificacion){
		int puntosAIncrementar = (int)notificacion.data;
		puntuacion+=puntosAIncrementar;
		ActualizarMarcador();
	}

	void ActualizarMarcador(){
		marcador.text = puntuacion.ToString();
	}

	void IncrementarMarcadorDiamantes(Notification notificacion2){
		int puntosAIncrementar2 = (int)notificacion2.data;
		puntuacion2+=puntosAIncrementar2;
		ActualizarMarcadorDiamantes();
	}

	void ActualizarMarcadorDiamantes(){
		marcadorDiamantes.text = puntuacion2.ToString();
	}

	void IncrementarMarcadorBates(Notification notificacion3){
		int puntosAIncrementar3 = (int)notificacion3.data;
		puntuacion3+=puntosAIncrementar3;
		ActualizarMarcadorBates();
	}
	
	void ActualizarMarcadorBates(){
		marcadorBates.text = puntuacion3.ToString();
	}
	
	// Update is called once per frame
	void Update () {
		
	}
}
