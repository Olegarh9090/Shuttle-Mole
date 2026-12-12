using UnityEngine;

namespace GameAudio
{
    [CreateAssetMenu(fileName = "NewSoundEffect", menuName = "Audio/Sound Effect")]
    public sealed class SoundEffect : ScriptableObject
    {
        [SerializeField] private AudioClip[] clips;
        [SerializeField, Range(0f, 1f)] private float volume = 1f;
        [SerializeField] private Vector2 pitchRange = Vector2.one;
        [SerializeField] private AudioCategory category = AudioCategory.Sfx;

        public AudioClip PickClip()
        {
            if (clips == null || clips.Length == 0) return null;
            return clips[Random.Range(0, clips.Length)];
        }

        public float PickPitch()
        {
            float min = Mathf.Min(pitchRange.x, pitchRange.y);
            float max = Mathf.Max(pitchRange.x, pitchRange.y);
            return Random.Range(min, max);
        }

        public float Volume => volume;
        public AudioCategory Category => category;
    }
}
