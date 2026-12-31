using EFT.UI;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using System.Reflection;
using UnityEngine;

namespace CustomUISounds
{
    class UISoundPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(GUISounds), nameof(GUISounds.PlayUISound));
        }

        [PatchPrefix]
        static bool Prefix(GUISounds __instance, EUISoundType soundType)
        {
            AudioClip custom = SoundManager.GetClip(soundType);

            if (custom == null)
            {
                return true;
            }

            __instance._uiAudioSource.outputAudioMixerGroup = __instance._uiMixerGroup;
            __instance._uiAudioSource.PlayOneShot(custom, 1f);
            return false;
        }
    }
}
