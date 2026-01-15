using FMODUnity;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Processors;
using UnityEngine.UI;
using static UnityEngine.Rendering.DebugUI;

public class OptionsMenu : MonoBehaviour {

	public GameObject menu;

	public Slider master;
	public Slider music;
	public Slider atmo;
	public Slider sfx;

	public Toggle skipTypewriter;
	public Toggle invertY;
	public Slider sensSlider;
	public InputActionReference lookAction;


	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Start() {
		master.onValueChanged.AddListener(OnMasterSlider);
		master.value = PlayerPrefs.GetFloat("MasterVolume", 0.5f);
		OnMasterSlider(master.value);

		music.onValueChanged.AddListener(OnMusicSlider);
		music.value = PlayerPrefs.GetFloat("MusicVolume", 0.5f);
		OnMusicSlider(music.value);

		skipTypewriter.onValueChanged.AddListener((a) => PlayerPrefs.SetInt("SkipTypewriter", System.Convert.ToInt32(a)));
		skipTypewriter.isOn = System.Convert.ToBoolean(PlayerPrefs.GetInt("SkipTypewriter", 0));

		invertY.onValueChanged.AddListener((a) => {
			PlayerPrefs.SetInt("InvertY", System.Convert.ToInt32(a));
			lookAction.action.ApplyParameterOverride((InvertVector2Processor p) => p.invertY, a);
		});
		invertY.isOn = System.Convert.ToBoolean(PlayerPrefs.GetInt("InvertY", 0));

		sensSlider.onValueChanged.AddListener((val) => {
			lookAction.action.ApplyParameterOverride((ScaleVector2Processor p) => p.x, val);
			lookAction.action.ApplyParameterOverride((ScaleVector2Processor p) => p.y, val);
		});


		//get volume aus FMOD
		RuntimeManager.GetBus("bus:/").getVolume(out float volume); //out heisst, die variabel (volume) wird erstellt und aus der Funktion zurückgegeben

		//buses herausfinden
		//RuntimeManager.StudioSystem.getBankList(out var banks);
		//for(int i = 0; i < banks.Length; i++) {
		//	banks[i].getBusList(out var buses);
		//	for(int n = 0; n < buses.Length; n++) {
		//		buses[n].getPath(out string path);
		//		Debug.Log(path);
		//	}
		//}
	}

	public void Activate() {
		menu.SetActive(true);
	}

	void OnMasterSlider(float value) {
		var result = RuntimeManager.GetBus("bus:/").setVolume(value);
		Debug.Log(result);
		//RuntimeManager.GetVCA("vca:/Master").setVolume(value);
		PlayerPrefs.SetFloat("MasterVolume", value);
	}

	void OnMusicSlider(float value) {
		RuntimeManager.GetBus("bus:/Music").setVolume(value);
		PlayerPrefs.SetFloat("MusicVolume", value);
	}
}
