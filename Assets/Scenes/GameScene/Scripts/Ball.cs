using UnityEngine;

public class Ball : MonoBehaviour
{
	// States
	public enum State { Idle, Shooting, Blocked }
	public State state = State.Idle;
	public State GetState() { return state; }
	public void SetState(State state) { this.state = state; }

	Rigidbody ball;
	public Transform goalLeft, goalRight;

	[Header("Spawn")]

	public float shootTime = 0.5f;
	public float spawnTime = 2f;
	public float spawnMargin = 3f;
	public bool randomSpawn;

	[Header("Kick")]

	public float kickForce = 15f;

	[Header("Lift")]

	public float liftForce = 10f;
	public bool randomHeight;
	public float[] heights;

	// Private
	private float timeBeforeShoot, timeBeforeSpawn, lastHeight = 0;
	private bool shoot = true;


	// Methods
	void Spawn(bool random)
	{
		ball.linearVelocity = Vector3.zero;
		ball.angularVelocity = Vector3.zero;

		// Spawn randomly between goal posts
		transform.position = random ? new Vector3(Random.Range(goalLeft.position.x - spawnMargin, goalRight.position.x + spawnMargin), 0.25f, 0) : Vector2.zero;

		SetState(State.Idle);
	}

	void Start()
	{
		ball = GetComponent<Rigidbody>();
		Spawn(false); // Always spawn at (0, 0, 0) on start
	}

	void Shoot(bool random)
	{
		Vector3 goalLeftVector = goalLeft.position - ball.transform.position;
		Vector3 goalRightVector = goalRight.position - ball.transform.position;

		float x = Random.Range(goalLeftVector.x, goalRightVector.x);
		float z = Random.Range(goalLeftVector.z, goalRightVector.z);
		float y = 0;

		// Forward force
		Vector3 kick = new Vector3(x, 0, z);
		ball.AddForce(kick.normalized * kickForce, ForceMode.Impulse);

		// Randomly choose ball height (without picking same in a row)
		if (random)
		{
			do
			{
				y = heights[Random.Range(0, heights.Length)];
			}
			while (lastHeight == y);
			lastHeight = y;
		}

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
					if (timeBeforeShoot > shootTime)
					{
						Shoot(randomHeight);
						timeBeforeShoot = 0;
					}
					break;
				case State.Shooting:
					timeBeforeSpawn += Time.deltaTime;
					if (timeBeforeSpawn > spawnTime)
					{
						Spawn(randomSpawn);
						timeBeforeSpawn = 0;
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
