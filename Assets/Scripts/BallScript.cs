using UnityEngine;
using TMPro;

public class BallScript : MonoBehaviour
{
	
	public Rigidbody2D myRB;
	public int Score;
	public TMP_Text scoreText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
	
	void updateScore(int newValue){
		Score = newValue;
		scoreText.text = Score.ToString();
	}
		
	
	
	private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.gameObject.name == "RimTrigger")
        {
            Debug.Log("Player entered the trigger!");
			updateScore(Score + 1);
        }
    }
	
	public void toss_ball_parabola(Vector2 targetPos, float launchAngleDeg){
		unfreeze_ball();
		float g = Mathf.Abs(Physics2D.gravity.y);

		Vector2 pos = transform.position;
		Vector2 displacement = targetPos - pos;
		float dx = displacement.x;
		float dy = displacement.y;
		float dt = Time.fixedDeltaTime;

		float absDx = Mathf.Abs(dx);
		float directionX = Mathf.Sign(dx);

		float angleRad = launchAngleDeg * Mathf.Deg2Rad;
		float cosAngle = Mathf.Cos(angleRad);
		float sinAngle = Mathf.Sin(angleRad);

		float denominator = 2f * (absDx * Mathf.Tan(angleRad) - dy) * cosAngle * cosAngle;

		float speedSquared = (g * absDx * absDx) / denominator;
		float launchSpeed = Mathf.Sqrt(speedSquared);
		
		// New code for launching projectile at peak position rather than the end position (like how it is in the cat game)
		

		float timeToPeak = Mathf.Sqrt((2f * dy) / g);

		float vy = (g * timeToPeak) + (0.5f * g * dt);

		float vx = dx / timeToPeak;
				

		myRB.linearVelocity = new Vector2(vx, vy);
	}
	
	public void freeze_ball(){
		myRB.constraints = RigidbodyConstraints2D.FreezeAll;
	}
	
	public void unfreeze_ball(){
		myRB.constraints = RigidbodyConstraints2D.None;

	}
	public void reset_ball(){
		transform.position = new Vector2(Random.Range(-4f, 4f), Random.Range(-1.65f, 2f));
		freeze_ball();
	}
}
