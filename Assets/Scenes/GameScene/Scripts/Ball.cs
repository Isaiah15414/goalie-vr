using UnityEngine;

public class Ball : MonoBehaviour
{
	// Ball
	Rigidbody ball;
	State state = State.Idle;

	[HideInInspector]
	public enum State { Idle, Shooting, Blocked }
	public State GetState() { return state; }
	public void SetState(State state) { this.state = state; }

	// Objects
	SphereCollider leftGrab, rightGrab;
	[SerializeField] GameObject leftController, rightController;
	[SerializeField] Transform goalLeft, goalRight;

	// Properties
	[SerializeField] float kickForce = 15f, liftForce = 10f;
	[SerializeField] bool randomSpawn, randomHeight;
	[SerializeField] float[] heights;

	// Sounds
	[SerializeField] AudioClip kickSound;
	[SerializeField] AudioClip catchSound;
	[SerializeField] AudioClip goalSound;

	float timeBeforeShoot, timeBeforeSpawn, shootTime = 0.5f, spawnTime = 2f;
	float lastHeight = 0, spawnMargin = 3f;
	bool shoot = true;

	// Methods
	void Spawn(bool random)
	{
		ball.linearVelocity = Vector3.zero;
		ball.angularVelocity = Vector3.zero;

		// Spawn randomly between goal posts
		transform.position = random ? new Vector3(Random.Range(
			goalLeft.position.x - spawnMargin, goalRight.position.x + spawnMargin), 0.25f, 0) : Vector2.zero;

		SetState(State.Idle);
	}

	void Start()
	{
		ball = GetComponent<Rigidbody>();
		leftGrab = leftController.GetComponent<SphereCollider>();
		rightGrab = rightController.GetComponent<SphereCollider>();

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

		AudioManager.instance.PlayClip(kickSound, transform, true);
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

	void OnCollisionEnter(Collision collision)
	{
		string objectHit = collision.gameObject.tag;

		switch (objectHit)
		{
			case "Left Grab":
				break;
			case "Right Grab":
				break;
			case "Left Hand":
			case "Right Hand":
				break;
			case "Goal":
				break;
		}
	}

	void OnCollisionExit(Collision collision)
	{

	}
}
