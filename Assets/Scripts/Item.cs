using UnityEngine;
using System.Collections;

public class Item : MonoBehaviour {

	public int puntosGanados = 5;
	public int diamantesTocados = 1;
	public int bastonesTocados = 1;

	// Use this for initialization
	void Start () {
		
	}
	
	// Update is called once per frame
	void Update () {
		
	}
	
	void OnTriggerEnter2D(Collider2D collider){
		if(collider.tag == "Player"){
			NotificationCenter.DefaultCenter().PostNotification(this, "IncrementarPuntos", puntosGanados);
			NotificationCenter.DefaultCenter().PostNotification(this, "IncrementarMarcadorDiamantes", diamantesTocados);
			NotificationCenter.DefaultCenter().PostNotification(this, "IncrementarMarcadorBates", bastonesTocados);
		}
		Destroy(gameObject);
	}
}
