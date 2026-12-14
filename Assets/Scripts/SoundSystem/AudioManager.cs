using System.Collections.Generic;
using UnityEngine;

namespace GameAudio
{
    [DisallowMultipleComponent]
    public sealed class AudioManager : MonoBehaviour
    {
        public static AudioManager Instance { get; private set; }

        [Header("Initial volume levels")]
        [SerializeField, Range(0f, 1f)] private float masterVolume = 1f;
        [SerializeField, Range(0f, 1f)] private float musicVolume = 0.8f;
        [SerializeField, Range(0f, 1f)] private float sfxVolume = 1f;
        [SerializeField, Range(0f, 1f)] private float uiVolume = 1f;

        private readonly List<Voice> voices = new List<Voice>();
        private AudioSource musicSource;

        private sealed class Voice
        {
            public AudioSource Source;
            public float SoundVolume;
            public AudioCategory Category;
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
            musicSource = CreateSource("Music", true);
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        /// <summary>Play a configured sound asset: AudioManager.Instance.PlaySound(jumpSound);</summary>
        public void PlaySound(SoundEffect sound)
        {
            if (sound == null) return;
            AudioClip clip = sound.PickClip();
            if (clip == null) return;

            Voice voice = FindFreeVoice();
            voice.SoundVolume = sound.Volume;
            voice.Category = sound.Category;
            voice.Source.clip = clip;
            voice.Source.pitch = sound.PickPitch();
            voice.Source.loop = false;
            ApplyVoiceVolume(voice);
            voice.Source.Play();
        }

        public void PlayMusic(AudioClip clip, bool loop = true)
        {
            if (musicSource == null || clip == null) return;
            if (musicSource.clip == clip && musicSource.isPlaying) return;
            musicSource.Stop();
            musicSource.clip = clip;
            musicSource.loop = loop;
            musicSource.volume = masterVolume * musicVolume;
            musicSource.Play();
        }

        public void StopMusic()
        {
            if (musicSource != null) musicSource.Stop();
        }

        public void SetMasterVolume(float value) { masterVolume = Mathf.Clamp01(value); RefreshVolumes(); }
        public void SetMusicVolume(float value) { musicVolume = Mathf.Clamp01(value); RefreshVolumes(); }
        public void SetSfxVolume(float value) { sfxVolume = Mathf.Clamp01(value); RefreshVolumes(); }
        public void SetUiVolume(float value) { uiVolume = Mathf.Clamp01(value); RefreshVolumes(); }

        private Voice FindFreeVoice()
        {
            foreach (Voice voice in voices)
            {
                if (!voice.Source.isPlaying) return voice;
            }

            Voice newVoice = new Voice { Source = CreateSource("SFX", false) };
            voices.Add(newVoice);
            return newVoice;
        }

        private AudioSource CreateSource(string sourceName, bool isMusic)
        {
            var child = new GameObject(sourceName);
            child.transform.SetParent(transform, false);
            var source = child.AddComponent<AudioSource>();
            source.playOnAwake = false;
            source.spatialBlend = 0f; // 2D audio
            source.loop = isMusic;
            return source;
        }

        private float CategoryVolume(AudioCategory category)
        {
            return category == AudioCategory.Ui ? uiVolume : sfxVolume;
        }

        private void ApplyVoiceVolume(Voice voice)
        {
            voice.Source.volume = masterVolume * CategoryVolume(voice.Category) * voice.SoundVolume;
        }

        private void RefreshVolumes()
        {
            if (musicSource != null) musicSource.volume = masterVolume * musicVolume;
            foreach (Voice voice in voices) ApplyVoiceVolume(voice);
        }
    }
}
