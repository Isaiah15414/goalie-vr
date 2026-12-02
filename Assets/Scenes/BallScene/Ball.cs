using UnityEngine;

public class Ball : MonoBehaviour
{
	Rigidbody ball;

	// Shooting
	public Transform goalLeft, goalRight, goalTop;
	public float force = 0f;

	// States
	public enum State { Idle, Shooting, Blocked }
	public State state = State.Idle;

	public State GetState() { return state; }
	public void SetState(State state) { this.state = state; }

	public void Spawn(bool randomX)
	{
		ball.linearVelocity = Vector3.zero;
		ball.angularVelocity = Vector3.zero;

		float x = randomX ? Random.Range(goalLeft.position.x, goalRight.position.x) : 0;
		float y = 0.5f;
		float z = 0f;
		transform.position = new Vector3(x, y, z);

		SetState(State.Idle);
	}

	void Start()
	{
		ball = GetComponent<Rigidbody>();
	}

	void Shoot(bool randomY)
	{
		float angle = CalculateBallAngle();

		float x = Random.Range(-Mathf.Cos(angle), Mathf.Cos(angle));
		float y = randomY ? Random.Range(0, goalTop.position.y / 2) : 0;
		float z = Mathf.Sin(angle);
		Vector3 direction = new Vector3(x, y, z);

		print(direction * force);
		ball.AddForce(direction * force, ForceMode.Impulse);
		SetState(State.Shooting);
	}

	void OnMouseDown()
	{
		Spawn(randomX: false);
		Shoot(randomY: false);
	}

	float CalculateBallAngle()
	{
		Vector3 goalLeftVector = goalLeft.position - ball.transform.position;
		Vector3 goalRightVector = goalRight.position - ball.transform.position;
		float margin = 1.5f;

		float goalLeftAngle = Mathf.Atan((goalLeftVector.x - margin) / goalLeftVector.z);
		float goalRightAngle = Mathf.Atan((goalRightVector.x + margin) / goalRightVector.z);

		float angle = -(goalLeftAngle - goalRightAngle);
		return angle;
	}

	void Update()
	{
		// print(CalculateBallAngle() * Mathf.Rad2Deg);
	}
}
