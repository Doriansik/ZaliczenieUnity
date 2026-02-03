using System;
using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance;
    public AudioSource SFXSource => audioSource;
    public AudioSource MusicSource => musicSource;

    [SerializeField] private SoundList[] soundList;
    [SerializeField] private AudioClip backgroundMusic;
    private AudioSource audioSource;

    private AudioSource musicSource;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            audioSource = GetComponent<AudioSource>();
            
            musicSource = gameObject.AddComponent<AudioSource>();
            musicSource.loop = true;
            musicSource.clip = backgroundMusic;
            musicSource.playOnAwake = false;
            
            if (backgroundMusic != null)
            {
                musicSource.Play();
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public static void PlaySound(SoundType soundType, float volume = 1f)
    {
        if (Instance == null)
        {
            return;
        }

        AudioClip[] clips = Instance.soundList[(int)soundType].Sounds;
        AudioClip randomClip = clips[UnityEngine.Random.Range(0, clips.Length)];
        Instance.audioSource.PlayOneShot(randomClip, volume);
    }

//#if UNITY_EDITOR
//    private void OnEnable()
//    {
//        string[] names = Enum.GetNames(typeof(SoundType));
//        Array.Resize(ref soundList, names.Length);
//        for (int i = 0; i < soundList.Length; i++) 
//        {
//            soundList[i].name = names[i];
//        }
//    }
//#endif

}

[Serializable]
public struct SoundList
{
    public AudioClip[] Sounds { get => sounds; }
    [HideInInspector] public string name;
    [SerializeField] private AudioClip[] sounds;
}

public enum SoundType
{
    Explosion,
    Heal,
}
