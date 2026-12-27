using UnityEngine;

namespace SlotGame
{
    public class MusicController : MonoBehaviour
    {
        [Header("Background Music")]
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioClip backgroundMusic;
        [SerializeField, Range(0f, 1f)] private float musicVolume = 0.25f;
        [SerializeField] private bool playOnStart = true;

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

        private void Start()
        {
            if (playOnStart)
            {
                PlayMusic();
            }
        }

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

        public void SetVolume(float volume)
        {
            musicVolume = Mathf.Clamp01(volume);
            if (musicSource != null)
            {
                musicSource.volume = musicVolume;
            }
        }

        public void ToggleMute()
        {
            if (musicSource == null) return;
            musicSource.mute = !musicSource.mute;
        }
    }
}