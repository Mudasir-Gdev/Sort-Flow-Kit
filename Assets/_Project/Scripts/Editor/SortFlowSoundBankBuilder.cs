using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

namespace SortFlowKit.Editor
{
    [InitializeOnLoad]
    internal static class SortFlowSoundBankBuilder
    {
        private const string SourceFolder = "Assets/_Project/Audio/SortFlowSounds";
        private const string BankAssetPath = "Assets/_Project/Resources/SortFlowSoundBank.asset";
        private const string SoundBankScriptPath = "Assets/_Project/Scripts/Core/SortFlowSoundBank.cs";

        static SortFlowSoundBankBuilder()
        {
            EditorApplication.delayCall += Rebuild;
        }

        [MenuItem("Sort Flow/Audio/Rebuild Sound Bank")]
        private static void Rebuild()
        {
            string[] soundNames =
            {
                "sfx-tap",
                "sfx-correct",
                "sfx-wrong",
                "sfx-merge",
                "sfx-coin",
                "sfx-booster",
                "sfx-win",
                "sfx-jam",
                "sfx-button",
                "sfx-star",
                "music-cozy-loop"
            };

            AudioClip[] clips = new AudioClip[soundNames.Length];
            bool foundClip = false;
            List<string> missingClips = new List<string>();
            for (int i = 0; i < soundNames.Length; i++)
            {
                string assetPath = SourceFolder + "/" + soundNames[i] + ".wav";
                clips[i] = AssetDatabase.LoadAssetAtPath<AudioClip>(assetPath);
                foundClip |= clips[i] != null;
                if (clips[i] == null)
                {
                    missingClips.Add(soundNames[i] + ".wav");
                }
            }

            if (!foundClip)
            {
                return;
            }

            if (missingClips.Count > 0)
            {
                Debug.LogError("Sort Flow sound bank rebuild skipped. Missing clips: " + string.Join(", ", missingClips));
                return;
            }

            SortFlowSoundBank bank = AssetDatabase.LoadAssetAtPath<SortFlowSoundBank>(BankAssetPath);
            if (bank != null &&
                AssetDatabase.GetAssetPath(MonoScript.FromScriptableObject(bank)) != SoundBankScriptPath)
            {
                AssetDatabase.DeleteAsset(BankAssetPath);
                bank = null;
            }

            if (bank == null)
            {
                bank = ScriptableObject.CreateInstance<SortFlowSoundBank>();
                AssetDatabase.CreateAsset(bank, BankAssetPath);
            }

            bool changed = false;
            for (int i = 0; i < 10; i++)
            {
                SortFlowSfx sound = (SortFlowSfx)i;
                if (clips[i] != null && bank.GetClip(sound) != clips[i])
                {
                    bank.SetClip(sound, clips[i]);
                    changed = true;
                }
            }

            if (clips[10] != null && bank.CozyLoop != clips[10])
            {
                bank.SetCozyLoop(clips[10]);
                changed = true;
            }

            if (changed)
            {
                EditorUtility.SetDirty(bank);
                AssetDatabase.SaveAssets();
            }
        }
    }
}
