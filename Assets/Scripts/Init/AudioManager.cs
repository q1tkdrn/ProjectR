using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    public Text timerText;
    public AudioClip musicClip;
    public AudioClip effectClip;
    public AudioSource musicSource;
    public AudioSource effectSource;
    public AudioMixer audioMixer;
    public float masterVol;
    public float musicVol;
    public float effevtVol;
    GameManagement gameManager;

    void Start()
    {
        gameManager = gameObject.GetComponent<GameManagement>();
        setVolume();
    }
    public void loadSong() {
        musicClip = gameManager.selectedMusic.song;
        musicSource.clip = musicClip;
    }
    public void setVolume() {
        masterVol = gameManager.masterVol;
        musicVol = gameManager.musicVol;
        effevtVol = gameManager.effevtVol;
        setAudioMixer("MasterVol", masterVol);
        setAudioMixer("MusicVol", musicVol);
        setAudioMixer("EffectVol", effevtVol);
    }
    public void setAudioMixer(string name, float vol) {
        if(vol > 0) {
            audioMixer.SetFloat(name, (vol-100) * 0.4f);
        } else audioMixer.SetFloat(name, -80f);
    }
    public void PlayEffect()
    {
        effectSource.PlayOneShot(effectClip);
    }
    public void PlayMusic()
    {
        musicSource.Play();
    }

    private void Update() {
    }
}