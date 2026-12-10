using UnityEngine;

public class AudioManager : MonoBehaviour
{
	public static AudioManager instance;
	[SerializeField] AudioSource audioSourceObject;

	void Awake()
	{
		if (instance == null)
		{
			instance = this;
		}
	}

	public void PlayClip(
		AudioClip clip,
		Transform spawnTransform,
		bool randomPitch = false,
		float volume = 1f)
	{
		AudioSource audioSource = Instantiate(audioSourceObject, spawnTransform);
		audioSource.clip = clip;
		audioSource.volume = volume;
		audioSource.pitch = randomPitch ? Random.Range(0.5f, 1.5f) : 1f;
		
		audioSource.Play();
		Destroy(audioSource.gameObject, audioSource.clip.length);
	}
}
