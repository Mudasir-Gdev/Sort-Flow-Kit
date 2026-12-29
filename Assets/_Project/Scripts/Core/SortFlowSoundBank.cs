using UnityEngine;

namespace SortFlowKit
{
    public enum SortFlowSfx
    {
        Tap,
        Correct,
        Wrong,
        Merge,
        Coin,
        Booster,
        Win,
        Jam,
        Button,
        Star
    }

    [CreateAssetMenu(menuName = "Sort Flow Kit/Audio Bank", fileName = "SortFlowSoundBank")]
    public sealed class SortFlowSoundBank : ScriptableObject
    {
        [SerializeField] private AudioClip tap;
        [SerializeField] private AudioClip correct;
        [SerializeField] private AudioClip wrong;
        [SerializeField] private AudioClip merge;
        [SerializeField] private AudioClip coin;
        [SerializeField] private AudioClip booster;
        [SerializeField] private AudioClip win;
        [SerializeField] private AudioClip jam;
        [SerializeField] private AudioClip button;
        [SerializeField] private AudioClip star;
        [SerializeField] private AudioClip cozyLoop;

        public AudioClip CozyLoop => cozyLoop;

        public AudioClip GetClip(SortFlowSfx sound)
        {
            switch (sound)
            {
                case SortFlowSfx.Tap:
                    return tap;
                case SortFlowSfx.Correct:
                    return correct;
                case SortFlowSfx.Wrong:
                    return wrong;
                case SortFlowSfx.Merge:
                    return merge;
                case SortFlowSfx.Coin:
                    return coin;
                case SortFlowSfx.Booster:
                    return booster;
                case SortFlowSfx.Win:
                    return win;
                case SortFlowSfx.Jam:
                    return jam;
                case SortFlowSfx.Button:
                    return button;
                case SortFlowSfx.Star:
                    return star;
                default:
                    return null;
            }
        }

#if UNITY_EDITOR
        public void SetClip(SortFlowSfx sound, AudioClip clip)
        {
            switch (sound)
            {
                case SortFlowSfx.Tap:
                    tap = clip;
                    break;
                case SortFlowSfx.Correct:
                    correct = clip;
                    break;
                case SortFlowSfx.Wrong:
                    wrong = clip;
                    break;
                case SortFlowSfx.Merge:
                    merge = clip;
                    break;
                case SortFlowSfx.Coin:
                    coin = clip;
                    break;
                case SortFlowSfx.Booster:
                    booster = clip;
                    break;
                case SortFlowSfx.Win:
                    win = clip;
                    break;
                case SortFlowSfx.Jam:
                    jam = clip;
                    break;
                case SortFlowSfx.Button:
                    button = clip;
                    break;
                case SortFlowSfx.Star:
                    star = clip;
                    break;
            }
        }

        public void SetCozyLoop(AudioClip clip)
        {
            cozyLoop = clip;
        }
#endif
    }
}
