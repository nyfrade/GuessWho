using UnityEngine;

public enum Sfx { Click, Eliminate, Correct, Wrong, Message, Whoosh }

// Put this on an empty GameObject in BOTH scenes. The first one survives scene changes
// (so the music doesn't restart); duplicates destroy themselves.
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Music")]
    [SerializeField] private AudioClip ambientLoop;
    [SerializeField, Range(0f, 1f)] private float musicVolume = 0.35f;

    [Header("SFX")]
    [SerializeField] private AudioClip click;
    [SerializeField] private AudioClip eliminate;
    [SerializeField] private AudioClip correct;
    [SerializeField] private AudioClip wrong;
    [SerializeField] private AudioClip message; // reserved for the chat later
    [SerializeField] private AudioClip whoosh;
    [SerializeField, Range(0f, 1f)] private float sfxVolume = 0.8f;

    private AudioSource musicSource;
    private AudioSource sfxSource;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        musicSource = gameObject.AddComponent<AudioSource>();
        musicSource.clip = ambientLoop;
        musicSource.loop = true;
        musicSource.volume = musicVolume;
        musicSource.playOnAwake = false;
        if (ambientLoop != null) musicSource.Play();

        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;
    }

    // Safe to call from anywhere, even if there is no AudioManager in the scene.
    public static void Play(Sfx sfx)
    {
        if (Instance == null) return;
        AudioClip clip = sfx switch
        {
            Sfx.Click => Instance.click,
            Sfx.Eliminate => Instance.eliminate,
            Sfx.Correct => Instance.correct,
            Sfx.Wrong => Instance.wrong,
            Sfx.Message => Instance.message,
            Sfx.Whoosh => Instance.whoosh,
            _ => null
        };
        if (clip != null) Instance.sfxSource.PlayOneShot(clip, Instance.sfxVolume);
    }
}