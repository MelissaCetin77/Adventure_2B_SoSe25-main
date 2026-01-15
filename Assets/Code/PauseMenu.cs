using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseMenu : MonoBehaviour {

	private InputAction pauseAction;

	public PlayerInput input;
	public DialogScreen dialogScreen;
	public GameObject menu;

	public Button resumeBtn;
	public Button optionsBtn;
	public Button exitBtn;
	public OptionsMenu optionsMenu;

	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Start() {
		pauseAction = input.currentActionMap.FindAction("Pause");
		pauseAction.performed += OnPause;
		dialogScreen.dialogScreenOpen.AddListener(OnDialogScreenOpen);
		resumeBtn.onClick.AddListener(() => OnPause(default));
		optionsBtn.onClick.AddListener(()=> optionsMenu.Activate());
		exitBtn.onClick.AddListener(() => SceneManager.LoadScene(0));
	}

	private void OnDialogScreenOpen(bool open) {
		if(open) {
			input.currentActionMap.FindAction("Pause").performed -= OnPause;
			input.currentActionMap.FindAction("Pause").performed += OnPause;
		}
	}

	private void OnPause(InputAction.CallbackContext obj) {
		bool paused = Time.timeScale == 0;
		paused = !paused;

		if(paused) {
			Time.timeScale = 0;
			menu.SetActive(true);
			input.SwitchCurrentActionMap("UI");
			input.currentActionMap.FindAction("Pause").performed -= OnPause;
			input.currentActionMap.FindAction("Pause").performed += OnPause;
		} else {
			Time.timeScale = 1;
			menu.SetActive(false);
			input.currentActionMap.FindAction("Pause").performed -= OnPause;
			if(!dialogScreen.gameObject.activeSelf) {
				input.SwitchCurrentActionMap("Player");
			}
		}
	}

	// Update is called once per frame
	void Update() {

	}
}
