using UnityEngine;
using System.Collections;
using GooglePlayGames;
using UnityEngine.SocialPlatforms;

public class BotonRanking : MonoBehaviour {

	private TextMesh textoBoton;
	
	void Awake(){
		textoBoton = GetComponent<TextMesh>();
	}

	// Use this for initialization
	void Start () {
	
	}
	
	// Update is called once per frame
	void Update () {
		textoBoton.color = Social.localUser.authenticated ? Color.white : Color.gray;
	}
	
	void OnMouseDown(){
		//audio.Play();
		
		if(Social.localUser.authenticated){
			((PlayGamesPlatform)Social.Active).ShowLeaderboardUI("CgkIkLPx8JIBEAIQBg");
		}else{
			Social.localUser.Authenticate((bool success) => {});
		}
	}
}
