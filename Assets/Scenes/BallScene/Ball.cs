using UnityEngine;
using UnityEngine.Experimental.XR.Interaction;

public class Ball : MonoBehaviour
{
	Rigidbody ball;
	public Transform goalLeft, goalRight, goalTop;

	// Shooting
	public float force = 5f;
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
		transform.position = new Vector3(0f, 0.25f, 0f);

		SetState(State.Idle);
	}

	void Start()
	{
		ball = GetComponent<Rigidbody>();
	}

	void Shoot()
	{
		float angle = CalculateBallAngle();

		float x = Random.Range(-Mathf.Cos(angle), Mathf.Cos(angle));
		float y = Random.Range(0, 4) / 4f;
		float z = Mathf.Sin(angle);
		Vector3 direction = new Vector3(x, y, z);

		print("Y: " + y);
		print(direction * force);
		ball.AddForce(direction * force, ForceMode.Impulse);
		SetState(State.Shooting);
	}

	void OnMouseDown()
	{
		Spawn();
		Shoot();
	}

	float CalculateBallAngle()
	{
		Vector3 goalLeftVector = goalLeft.position - ball.transform.position;
		Vector3 goalRightVector = goalRight.position - ball.transform.position;
		float margin = 6f;

		float goalLeftAngle = Mathf.Atan((goalLeftVector.x - margin) / goalLeftVector.z);
		float goalRightAngle = Mathf.Atan((goalRightVector.x + margin) / goalRightVector.z);

		float angle = -(goalLeftAngle - goalRightAngle);
		return angle;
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
						Shoot();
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
		AutoShoot();
	}
}
