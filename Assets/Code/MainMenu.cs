using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour {

	public Button startBtn;

	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Start() {

		if(MusicSystem.musicInstance.handle != null){
			MusicSystem.musicInstance.setParameterByNameWithLabel("MusicForest", "Night");
		}

		startBtn.onClick.AddListener(() => {
			MusicSystem.musicInstance.setParameterByNameWithLabel("MusicForest", "Day");
			SceneManager.LoadScene(1);

			});
	}

}
