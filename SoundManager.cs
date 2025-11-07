using System;
using UnityEngine;
using Random = UnityEngine.Random;

public class SoundManager : MonoBehaviour
{
    public static SoundManager Instance { get; private set; }
    
    private const string SOUND_VOLUME = "SoundVolume";
    
    [SerializeField] private AudioClip fridgeOpenSound;
    [SerializeField] private AudioClip fridgeCloseSound;
    [SerializeField] private AudioClip[] footsteps;
    [SerializeField] private AudioClip uiSelectSound;
    [SerializeField] private AudioClip pickedUpSound;
    [SerializeField] private AudioClip errorSound;
    [SerializeField] private AudioClip fryingSound; // already set in Stove
    [SerializeField] private AudioClip cuttingSound;
    [SerializeField] private AudioClip microwaveStart;
    [SerializeField] private AudioClip microwaveEnd;
    [SerializeField] private AudioClip microwaveWorking;
    [SerializeField] private AudioClip fillWaterCup;
    [SerializeField] private AudioClip soundtrack;
    [SerializeField] private AudioClip gameWin;
    [SerializeField] private AudioClip gameLose;
    [SerializeField] private AudioClip successDeliver;
    
    private AudioSource audioSource;

    private float volume = 0.9f;
    private void Awake()
    {
        Instance = this;
        audioSource = GetComponent<AudioSource>();
        
        if (PlayerPrefs.HasKey(SOUND_VOLUME))
        {
            volume = PlayerPrefs.GetFloat(SOUND_VOLUME);
        }
    }

    private void Start()
    {
        audioSource.volume = this.volume;
        audioSource.clip = soundtrack;
        audioSource.loop = true;
        audioSource.Play();
    }

    public void PlayFridgeClosedSound()
    {
        
        AudioSource.PlayClipAtPoint(fridgeCloseSound, Fridge.Instance.transform.position, 4f * volume);
    }

    public void PlayFridgeOpenSound()
    {
        AudioSource.PlayClipAtPoint(fridgeOpenSound, Fridge.Instance.transform.position, 4f * volume);
    }

    public void PlayFootsteps()
    {
        AudioSource.PlayClipAtPoint(footsteps[Random.Range(0, footsteps.Length)], Player.Instance.transform.position, 1f * volume);
    }

    public void PlayUISelectSound()
    {
        AudioSource.PlayClipAtPoint(uiSelectSound, Fridge.Instance.transform.position, 1f * volume);
    }

    public void PlayPickedUpSound(Vector3 position)
    {
        AudioSource.PlayClipAtPoint(pickedUpSound, position, 1f * volume);
    }

    public void PlayErrorSound(Vector3 position)
    {
        AudioSource.PlayClipAtPoint(errorSound, position, 1f * volume);
    }
    
    public void PlayFryingSound(AudioSource source, Vector3 position)
    {
        source.volume = this.volume;
        source.Play();
    }

    public void StopFryingSound(AudioSource source)
    {
        source.Stop();
    }

    public void PlayCuttingSound(Vector3 position)
    {
        AudioSource.PlayClipAtPoint(cuttingSound, position, 1f * volume);
    }

    public void PlayMicrowaveStart(Vector3 position)
    {
        AudioSource.PlayClipAtPoint(microwaveStart, position, 1f * volume);
    }
    
    public void PlayMicrowaveEnd(Vector3 position)
    {
        AudioSource.PlayClipAtPoint(microwaveEnd, position, 1f * volume);
    }
    
    public void PlayMicrowaveWorking(Vector3 position)
    {
        AudioSource.PlayClipAtPoint(microwaveWorking, position, 1f * volume);
    }
    
    public void PlayFillWaterCup(AudioSource source)
    {
        source.clip = fillWaterCup;
        source.volume = this.volume;
        source.Play();  
    }

    public void StopFillWaterCup(AudioSource source)
    {
        source.Stop();   
    }

    public void PlaySoundtrack()
    {
        audioSource.volume = this.volume;
        audioSource.Play();
    }
    
    public void StopSoundtrack()
    {
        audioSource.Stop();
    }
    
    public void PlayGameWin()
    {
        AudioSource.PlayClipAtPoint(gameWin, transform.position, 1f * volume);
    }
    
    public void PlayGameLose()
    {
        AudioSource.PlayClipAtPoint(gameLose, transform.position, 1f * volume);
    }
    
    public void PlaySuccessDeliver()
    {
        AudioSource.PlayClipAtPoint(successDeliver, transform.position, 1f * volume);
    }

    public void ChangeVolume()
    {
        volume += 0.1f;

        if (volume > 1f)
        {
            volume = 0f;
        }
        
        PlayerPrefs.SetFloat(SOUND_VOLUME, volume);
        PlayerPrefs.Save();
    }

    public int GetVolume()
    {
        return Mathf.RoundToInt(10 * volume);   
    }

    public void UpdateVolume() // for the looping soundtrack
    {
        audioSource.volume = this.volume;   
    }
}
