using UnityEngine;

public class Ball : MonoBehaviour
{
	Rigidbody ball;
	public Transform goalLeft, goalRight;

	// Shooting
	float kickForce = 15f, liftForce = 10f;
	float timeBeforeShoot, timeBeforeRespawn, totalShootTime = 0.5f, totalRespawnTime = 2f;
	bool shoot = true;

	// Shooting - Height
	public float[] heights = { 0f, 0.1f, 0.2f, 0.3f, 0.4f, 0.5f };
	float lastHeight = 0f;

	// States
	public enum State { Idle, Shooting, Blocked }
	public State state = State.Idle;

	public State GetState() { return state; }
	public void SetState(State state) { this.state = state; }

	public void Spawn(bool randomX)
	{
		ball.linearVelocity = Vector3.zero;
		ball.angularVelocity = Vector3.zero;

		// Spawn randomly between goal posts
		transform.position = new Vector3(
			Random.Range(goalLeft.position.x, goalRight.position.x), 0.25f, 0f);

		SetState(State.Idle);
	}

	void Start()
	{
		ball = GetComponent<Rigidbody>();
		Spawn(true);
	}

	void Shoot(bool randomY)
	{
		Vector3 goalLeftVector = goalLeft.position - ball.transform.position;
		Vector3 goalRightVector = goalRight.position - ball.transform.position;

		float x = Random.Range(goalLeftVector.x, goalRightVector.x);
		float z = Random.Range(goalLeftVector.z, goalRightVector.z);
		float y;

		// Forward force
		Vector3 kick = new Vector3(x, 0, z);
		ball.AddForce(kick.normalized * kickForce, ForceMode.Impulse);

		// Randomly choose ball height (without picking same in a row)
		do
		{
			y = heights[Random.Range(0, heights.Length)];
		}
		while (lastHeight == y);
		lastHeight = y;

		// Upward force
		Vector3 lift = new Vector3(0, y, 0);
		ball.AddForce(lift * liftForce, ForceMode.Impulse);

		SetState(State.Shooting);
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
						Shoot(true);
						timeBeforeShoot = 0;
					}
					break;
				case State.Shooting:
					timeBeforeRespawn += Time.deltaTime;
					if (timeBeforeRespawn > totalRespawnTime)
					{
						Spawn(true);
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
