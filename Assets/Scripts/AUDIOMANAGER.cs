using UnityEngine;
using UnityEngine.Audio;
public class AUDIOMANAGER : MonoBehaviour
{
    public static AUDIOMANAGER Instance;

    [SerializeField] private Sound[] sounds;

    // public enum SoundType // ei käytössä, ehkä volume settings menuun jos ehtii.
    // {
    //     SFX,
    //     Music
    // }


    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            PlayAudio("Music");
        }
        else
        {
            Destroy(gameObject);
        }
    }
    /*
    PlayAudion voi lisätä muihin skripteihin näin:
    AUDIOMANAGER.Instance.PlayAudio("SoundName");
    
    Audio ihminen päättää clipin, volyymin, looppauksen, jne,
    lisäämällä ne Sound[] sounds -taulukkoon inspectorissa, AUDIOMANAGERin kohdalla.
    */
    public void PlayAudio(string soundName)
    {
        Sound sound = System.Array.Find(
            sounds,
            s => s.name == soundName
        );

        if (sound == null || sound.clip == null)
        {
            Debug.LogWarning("Sound not found: " + soundName);
            return;
        }

        GameObject audioObject = new GameObject(soundName + "Source");
        AudioSource source = audioObject.AddComponent<AudioSource>();

        source.clip = sound.clip;
        source.volume = sound.volume;
        source.loop = sound.loop;

        source.Play();

        if (!sound.loop)
        {
            Destroy(audioObject, sound.clip.length);
        }
    }

    
}
