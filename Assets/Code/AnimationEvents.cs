using FMOD.Studio;
using FMODUnity;
using UnityEngine;

public class AnimationEvents : MonoBehaviour {

	private EventInstance eventInstance;
	public EventReference footstepEvent;


	public LayerMask groundLayer;

	private void Start() {
		eventInstance = RuntimeManager.CreateInstance(footstepEvent);
	}

	//muss 1:1 gleich heissen wie das animation event
	public void Footstep() {

		if(Physics.Raycast(transform.position + new Vector3(0,10,0), Vector3.down, out RaycastHit hit, 9999f, groundLayer)) {
			eventInstance.set3DAttributes(RuntimeUtils.To3DAttributes(transform));
			eventInstance.setParameterByNameWithLabel("Footsteps", hit.transform.tag);

			//Debug.Log("footstep");
		}
		eventInstance.start();

		//RuntimeManager.PlayOneShot("event:/SFX_Footsteps");
		//RuntimeManager.PlayOneShot(footstepEvent);

	}
}
