using UnityEngine;

namespace SlotGame
{
    // Looks after the background music
    public class MusicController : MonoBehaviour
    {
        [Header("Background Music")]
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioClip backgroundMusic;
        [SerializeField, Range(0f, 1f)] private float musicVolume = 0.25f;
        [SerializeField] private bool playOnStart = true;

        // Finds or creates a speaker and sets the music to loop quietly
        private void Awake()
        {
            if (musicSource == null)
            {
                musicSource = GetComponent<AudioSource>();
            }

            if (musicSource == null)
            {
                musicSource = gameObject.AddComponent<AudioSource>();
            }

            musicSource.loop = true;
            musicSource.playOnAwake = false;
            musicSource.spatialBlend = 0f;
            musicSource.volume = musicVolume;

            if (backgroundMusic != null)
            {
                musicSource.clip = backgroundMusic;
            }
        }

        // Begins the music right away if that option is switched on
        private void Start()
        {
            if (playOnStart)
            {
                PlayMusic();
            }
        }

        // Starts the track but never restarts it if it is already playing
        public void PlayMusic()
        {
            if (musicSource == null || backgroundMusic == null) return;

            musicSource.volume = musicVolume;
            if (musicSource.clip != backgroundMusic)
            {
                musicSource.clip = backgroundMusic;
            }

            if (!musicSource.isPlaying)
            {
                musicSource.Play();
            }
        }

        // Changes the loudness and keeps it within a safe range
        public void SetVolume(float volume)
        {
            musicVolume = Mathf.Clamp01(volume);
            if (musicSource != null)
            {
                musicSource.volume = musicVolume;
            }
        }

        // Flips between silent and audible while the track keeps running
        public void ToggleMute()
        {
            if (musicSource == null) return;
            musicSource.mute = !musicSource.mute;
        }
    }
}