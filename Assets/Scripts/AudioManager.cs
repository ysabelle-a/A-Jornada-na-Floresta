
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance;

    private AudioSource musicSource;
    private AudioSource effectsSource;

    private AudioClip musicClip;
    private AudioClip jumpClip;
    private AudioClip collectClip;
    private AudioClip damageClip;
    private AudioClip victoryClip;

    private const int SampleRate = 44100;

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        musicSource = gameObject.AddComponent<AudioSource>();
        effectsSource = gameObject.AddComponent<AudioSource>();

        musicSource.loop = true;
        musicSource.volume = 0.12f;

        effectsSource.volume = 0.45f;

        CreateSounds();

        musicSource.clip = musicClip;
        musicSource.Play();
    }

    void CreateSounds()
    {
        jumpClip = CreateTone("Jump", 520f, 0.15f);
        collectClip = CreateTone("Collect", 880f, 0.22f);
        damageClip = CreateTone("Damage", 160f, 0.30f);
        victoryClip = CreateVictory();

        musicClip = CreateMusic();
    }

    AudioClip CreateTone(string clipName, float frequency, float duration)
    {
        int samples = Mathf.RoundToInt(SampleRate * duration);
        float[] data = new float[samples];

        for (int i = 0; i < samples; i++)
        {
            float time = (float)i / SampleRate;
            float envelope = 1f - ((float)i / samples);

            data[i] = Mathf.Sin(2f * Mathf.PI * frequency * time)
                      * envelope * 0.35f;
        }

        AudioClip clip = AudioClip.Create(
            clipName, samples, 1, SampleRate, false
        );

        clip.SetData(data, 0);
        return clip;
    }

    AudioClip CreateVictory()
    {
        float[] notes = { 523.25f, 659.25f, 783.99f, 1046.5f };
        return CreateSequence("Victory", notes, 0.22f);
    }

    AudioClip CreateSequence(string clipName, float[] notes, float noteDuration)
    {
        int samplesPerNote = Mathf.RoundToInt(SampleRate * noteDuration);
        int totalSamples = samplesPerNote * notes.Length;
        float[] data = new float[totalSamples];

        for (int n = 0; n < notes.Length; n++)
        {
            for (int i = 0; i < samplesPerNote; i++)
            {
                int index = n * samplesPerNote + i;
                float time = (float)i / SampleRate;
                float envelope = 1f - ((float)i / samplesPerNote);

                data[index] = Mathf.Sin(
                    2f * Mathf.PI * notes[n] * time
                ) * envelope * 0.35f;
            }
        }

        AudioClip clip = AudioClip.Create(
            clipName, totalSamples, 1, SampleRate, false
        );

        clip.SetData(data, 0);
        return clip;
    }

    AudioClip CreateMusic()
    {
        float[] notes =
        {
            261.63f, 329.63f, 392.00f, 329.63f,
            293.66f, 349.23f, 440.00f, 349.23f,
            261.63f, 329.63f, 392.00f, 523.25f,
            392.00f, 329.63f, 293.66f, 261.63f
        };

        return CreateSequence("ForestMusic", notes, 0.35f);
    }

    public void PlayJump()
    {
        effectsSource.PlayOneShot(jumpClip);
    }

    public void PlayCollect()
    {
        effectsSource.PlayOneShot(collectClip);
    }

    public void PlayDamage()
    {
        effectsSource.PlayOneShot(damageClip);
    }

    public void PlayVictory()
    {
        musicSource.Stop();
        effectsSource.PlayOneShot(victoryClip);
    }
}
