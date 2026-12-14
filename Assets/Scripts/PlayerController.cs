using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerScript : MonoBehaviour

{
	
	public Vector2 screenPosition;
	public GameObject basketball;
	public bool canShoot = true;
	public BallScript basketballScript;
	public RoundManager roundManager;
	

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    
	
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        basketballScript = basketball.GetComponent<BallScript>();
		roundManager = roundManager.GetComponent<RoundManager>();

    }
	
	IEnumerator shoot_ball(){
		Vector3 mouseScreenPos = new Vector3(screenPosition.x, screenPosition.y, Mathf.Abs(Camera.main.transform.position.z));
		Vector2 worldTargetPos = Camera.main.ScreenToWorldPoint(mouseScreenPos);

		basketballScript.toss_ball_parabola(worldTargetPos, 75.0f);
		roundManager.disableShooting();

		yield return new WaitForSeconds(5f);	
		roundManager.swapActivePlayer();
		roundManager.enableShooting();
	}

    // Update is called once per frame
    void Update()
    {
        if (Mouse.current != null){
			screenPosition = Mouse.current.position.ReadValue();

		}
		
		if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame && roundManager.canShoot()){
			
			StartCoroutine(shoot_ball());
		}
		
		if (Keyboard.current.zKey.wasPressedThisFrame){
			basketballScript.reset_ball();

		}
    }
}
