using UnityEngine;
using UnityEngine.UI;

namespace SortFlowKit
{
    public sealed class SortFlowAudioManager : MonoBehaviour
    {
        private const string MutePreferenceKey = "SortFlowKit.Audio.Muted";
        private const string SoundBankResourcePath = "SortFlowSoundBank";

        private static SortFlowAudioManager instance;

        private SortFlowSoundBank soundBank;
        private AudioSource sfxSource;
        private AudioSource musicSource;

        public static SortFlowAudioManager Instance => instance;
        public bool IsMuted { get; private set; }

        public static SortFlowAudioManager EnsureCreated()
        {
            if (instance != null)
            {
                return instance;
            }

            instance = FindAnyObjectByType<SortFlowAudioManager>();
            if (instance == null)
            {
                GameObject audioObject = new GameObject("SortFlowAudioManager");
                instance = audioObject.AddComponent<SortFlowAudioManager>();
            }

            return instance;
        }

        public static void Play(SortFlowSfx sound)
        {
            if (instance != null)
            {
                instance.PlayInternal(sound);
            }
        }

        public static void BindButton(Button button)
        {
            if (button != null)
            {
                button.onClick.AddListener(() => Play(SortFlowSfx.Button));
            }
        }

        public bool ToggleMute()
        {
            IsMuted = !IsMuted;
            PlayerPrefs.SetInt(MutePreferenceKey, IsMuted ? 1 : 0);
            PlayerPrefs.Save();
            ApplyMute();
            return IsMuted;
        }

        private void Awake()
        {
            if (instance != null && instance != this)
            {
                Destroy(gameObject);
                return;
            }

            instance = this;
            DontDestroyOnLoad(gameObject);

            if (FindAnyObjectByType<AudioListener>() == null)
            {
                gameObject.AddComponent<AudioListener>();
            }

            IsMuted = PlayerPrefs.GetInt(MutePreferenceKey, 0) != 0;
            soundBank = Resources.Load<SortFlowSoundBank>(SoundBankResourcePath);
            if (soundBank == null)
            {
                Debug.LogError(
                    "Sort Flow audio bank is missing. Ensure SortFlowSoundBank is generated under a Resources folder.");
            }

            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.playOnAwake = false;
            sfxSource.loop = false;
            sfxSource.spatialBlend = 0f;
            sfxSource.volume = 0.8f;

            musicSource = gameObject.AddComponent<AudioSource>();
            musicSource.playOnAwake = false;
            musicSource.loop = true;
            musicSource.spatialBlend = 0f;
            musicSource.volume = 0.16f;
            musicSource.clip = soundBank == null ? null : soundBank.CozyLoop;
            if (musicSource.clip != null)
            {
                musicSource.Play();
            }

            ApplyMute();
        }

        private void OnDestroy()
        {
            if (instance == this)
            {
                instance = null;
            }
        }

        private void PlayInternal(SortFlowSfx sound)
        {
            if (IsMuted || soundBank == null || sfxSource == null)
            {
                return;
            }

            AudioClip clip = soundBank.GetClip(sound);
            if (clip != null)
            {
                sfxSource.PlayOneShot(clip);
            }
        }

        private void ApplyMute()
        {
            if (sfxSource != null)
            {
                sfxSource.mute = IsMuted;
            }

            if (musicSource != null)
            {
                musicSource.mute = IsMuted;
            }
        }
    }
}
