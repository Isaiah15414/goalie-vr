using UnityEngine;
using UnityEngine.Experimental.XR.Interaction;

public class Ball : MonoBehaviour
{
	Rigidbody ball;
	public Transform goalLeft, goalRight, goalTop;
	float goalLeftAngle, goalRightAngle;

	// Shooting
	float force = 10f;
	float timeBeforeShoot, timeBeforeRespawn, totalShootTime = 0.5f, totalRespawnTime = 2f;
	bool shoot = true;

	// States
	public enum State { Idle, Shooting, Blocked }
	public State state = State.Idle;

	public State GetState() { return state; }
	public void SetState(State state) { this.state = state; }

	public void Spawn()
	{
		ball.linearVelocity = Vector3.zero;
		ball.angularVelocity = Vector3.zero;
		transform.position = new Vector3(0f, 0.25f, 10f);

		SetState(State.Idle);
	}

	void Start()
	{
		ball = GetComponent<Rigidbody>();
		Spawn();
	}

	float CalculateBallAngle()
	{
		Vector3 goalLeftVector = goalLeft.position - ball.transform.position;
		Vector3 goalRightVector = goalRight.position - ball.transform.position;

		goalLeftAngle = Mathf.Atan(goalLeftVector.x / goalLeftVector.z);
		goalRightAngle = Mathf.Atan(goalRightVector.x / goalRightVector.z);

		return Random.Range(goalLeftAngle, goalRightAngle);
	}

	void Shoot(bool lob)
	{
		float angle = CalculateBallAngle();

		float x = Mathf.Cos(angle);
		float y = lob ? Random.Range(1, 5) / 4f : 0;
		float z = Mathf.Sin(angle);

		Vector3 direction = new Vector3(x * force, y, z * force);

		// print("Direction: " + direction);
		ball.AddForce(direction, ForceMode.Impulse);
		SetState(State.Shooting);
	}

	void OnMouseDown()
	{
		Spawn();
	}

	void AutoShoot()
	{

		if (shoot)
		{
			switch (state)
			{
				case State.Idle:
					timeBeforeShoot += Time.deltaTime;
					if (timeBeforeShoot > totalShootTime)
					{
						Shoot(false);
						timeBeforeShoot = 0;
					}
					break;
				case State.Shooting:
					timeBeforeRespawn += Time.deltaTime;
					if (timeBeforeRespawn > totalRespawnTime)
					{
						Spawn();
						timeBeforeRespawn = 0;
					}
					break;
				case State.Blocked:
					break;
			}
		}
	}

	void Update()
	{
		// print("left: " + goalLeftAngle * Mathf.Rad2Deg);
		// print("right: " + goalRightAngle * Mathf.Rad2Deg);

		AutoShoot();
	}
}
