using FMOD.Studio;
using FMODUnity;
using UnityEngine;

public class MusicSystem : MonoBehaviour {

	public static EventInstance musicInstance;


	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Start() {
		musicInstance = RuntimeManager.CreateInstance("event:/MUS_WinterForest");
		musicInstance.setParameterByNameWithLabel("MusicForest", "Night");
		musicInstance.start();

	}
}
