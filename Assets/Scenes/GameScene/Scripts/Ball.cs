using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class Ball : MonoBehaviour
{
	// Ball
	Rigidbody ball;
	XRGrabInteractable ballGrab;
	State state = State.Idle;

	[HideInInspector]
	public enum State { Idle, Shooting, Grabbed }

	// Objects
	[SerializeField] GameObject leftController, rightController;
	[SerializeField] Transform goalLeft, goalRight;
	[SerializeField] GameObject ballsCaughtObject;
	TextMeshPro ballsCaughtText;
	int ballsCaught = 0;

	// Properties
	[SerializeField] float kickForce = 15f, liftForce = 10f;
	[SerializeField] bool randomSpawn, randomHeight;
	[SerializeField] float[] heights;

	// Sounds
	[SerializeField] AudioClip kickSound;
	[SerializeField] AudioClip grabSound;
	[SerializeField] AudioClip goalSound;

	float timeBeforeShoot, timeBeforeSpawn, shootTime = 0.5f, spawnTime = 2f;
	float lastHeight = 0, spawnMargin = 3f;
	bool shoot = false;

	IEnumerator Wait(float seconds)
	{
		yield return new WaitForSeconds(seconds);
	}

	// Methods
	void Spawn(bool random)
	{
		ball.linearVelocity = Vector3.zero;
		ball.angularVelocity = Vector3.zero;

		// Spawn randomly between goal posts
		float x = random ? Random.Range(goalLeft.localPosition.x - spawnMargin, goalRight.localPosition.x + spawnMargin) : 0;
		transform.localPosition = new Vector3(x, 0.25f, -10);

		state = State.Idle;
	}

	void Start()
	{
		ball = GetComponent<Rigidbody>();
		ballGrab = GetComponent<XRGrabInteractable>();
		ballsCaughtText = ballsCaughtObject.GetComponent<TextMeshPro>();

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
		state = State.Shooting;
	}

	void AutoShoot()
	{
		if (state == State.Idle)
		{
			timeBeforeShoot += Time.deltaTime;
			if (timeBeforeShoot > shootTime)
			{
				Shoot(randomHeight);
				timeBeforeShoot = 0;
			}
		}
		else
		{
			timeBeforeSpawn += Time.deltaTime;
			if (timeBeforeSpawn > spawnTime)
			{
				if (state == State.Grabbed) ballGrab.enabled = false;
				Spawn(randomSpawn);
				timeBeforeSpawn = 0;
			}
		}
	}

	public void OnClick()
	{
		shoot = true;
		Wait(2);
	}

	public void Grab()
	{
		state = State.Grabbed;
		ballsCaught += 1;
		ballsCaughtText.text = "Caught: " + ballsCaught;
		// AudioManager.instance.PlayClip(grabSound, transform);  // audio is too delayed
	}

	void Update()
	{
		if (shoot) AutoShoot();

		switch (state)
		{
			case State.Idle:
				ballGrab.enabled = true;
				break;
			case State.Shooting:
				break;
			case State.Grabbed:
				break;
		}
	}
}
