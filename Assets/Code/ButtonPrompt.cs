using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class ButtonPrompt : MonoBehaviour {


	public PlayerInput input;
	public string[] prompts;
	public TextMeshProUGUI textbox;

	public Sprite[] sprites;
	public Image image;

	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Start() {
		input.onControlsChanged += OnControlsChanged;
		input.SwitchCurrentControlScheme(input.defaultControlScheme);
	}

	void Update() {
		if(Input.GetKeyDown(KeyCode.C)) {
			input.SwitchCurrentControlScheme("Gamepad");
		}
	}

	public void Activate(bool active){
		textbox.enabled = active;
	}

	private void OnControlsChanged(PlayerInput obj) {
		Debug.Log(input.currentControlScheme);
		int index = 0;
		if(input.currentControlScheme.Contains("Keyboard"))
			index = 0;
		else if(input.currentControlScheme.Contains("Gamepad"))
			index = 1;


		textbox.text = prompts[index];
		image.sprite = sprites[index];
	}
}
