using UnityEngine;
using System.Collections;
using GoogleMobileAds;
using GoogleMobileAds.Api;

public class AdsManager : MonoBehaviour {
	
	public static AdsManager manager;    // Patron Singleton
	
	void Awake ()
	{
		if(manager == null)
		{
			// Persistente entre escenas
			DontDestroyOnLoad(gameObject);
			manager = this;
		}
		else if (manager != this)
		{
			// Solo puede haber 1
			Destroy (gameObject);
		}    
	}
	
	void Start()
	{
		// Creacion del banner
		BannerView bannerView = new BannerView("ca-app-pub-5354050361031553/7728686229", AdSize.Banner, AdPosition.Top);
		// Creacion de la peticion de anuncio
		AdRequest request = new AdRequest.Builder().Build();
		// Carga del anuncio
		bannerView.LoadAd(request);
	}
}
