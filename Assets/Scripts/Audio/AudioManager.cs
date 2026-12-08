using System;
using UnityEngine;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    [SerializeField] private Sound[] sounds;
    [SerializeField] private AudioMixerGroup mixer;
    public static AudioManager Instance;


    private void Awake()
    {
        if(Instance != null)
        {
            Destroy(Instance);
        }

        Instance = this;

        foreach(Sound s in sounds)
        {
            s.source = gameObject.AddComponent<AudioSource>();
            s.source.clip = s.clip;

            s.source.volume = s.volume;
            s.source.pitch = s.pitch;

            s.source.outputAudioMixerGroup = mixer;
        }
    }

    public void PlaySound(string name)
    {
        Sound s = Array.Find(sounds, sound => sound.name == name);

        if (s == null)
        {
            Debug.LogWarning($"Sound {name} not found.");
            return;
        }

        s.source.Play();
    }

}

[System.Serializable]
public class Sound
{
    public string name;
    public AudioClip clip;

    [Range(0,1f)]
    public float volume;
    [Range(0,3f)]
    public float pitch;

    [HideInInspector]
    public AudioSource source;
}