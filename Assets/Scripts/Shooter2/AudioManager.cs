
using UnityEngine;

public class AudioManager : MonoBehaviour
{

    public static AudioManager instance;

    private AudioSource musicSource;
    private AudioSource ambientSource;
    private float musicVolume, sfxVolume;

    [SerializeField] GameObject SfxPrefab;
    
    


    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);

        }
        else
        {
            Destroy(gameObject);
        }
        musicSource = gameObject.AddComponent<AudioSource>();
        ambientSource = gameObject.AddComponent<AudioSource>();
    }
    public void PlayMusic(AudioClip _music)
    {
        musicSource.clip = _music;
        musicSource.Play();
    }

    public void StopMusic()
    {
        musicSource.Stop();
    }

    public void PlaySFX(AudioClip _sfx, Vector3 _position,float _volume)
    {
        GameObject SFXClone = Instantiate(SfxPrefab, _position, Quaternion.identity);
        SFXClone.GetComponent<AudioSource>().clip = _sfx;
        SFXClone.GetComponent<AudioSource>().volume = sfxVolume;
        SFXClone.GetComponent <AudioSource>().Play();
        Destroy(SFXClone, _sfx.length);
    }
    public void SetMusicVolume(float _volume)
    { 
        //musicVolume = _volume;
        musicSource.volume = _volume;
    } 
    public void SetSfxVolume(float _volume)
    {
        //sfxVolume = _volume
        ambientSource.volume = _volume;

    }
}
