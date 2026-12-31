using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace CustomUISounds
{
    [BepInPlugin(PluginGuid, PluginName, PluginVersion)]
    [BepInDependency("com.sptushonka.core")]
    public class Plugin : BasePlugin
    {
        public const string PluginGuid = "com.hj.customuisounds";
        public const string PluginName = "CustomUISounds";
        public const string PluginVersion = "1.2.0";

        public static new ManualLogSource Log;

        ConfigEntry<string> soundPack;

        public override void Load()
        {
            Log = base.Log;

            BuildDropdown();

            new UISoundPatch().Enable();

            SoundManager.LoadPack(soundPack.Value);
            soundPack.SettingChanged += (sender, args) => SoundManager.LoadPack(soundPack.Value);
            AudioSettings.OnAudioConfigurationChanged += SoundManager.OnAudioReset;
        }

        // Fills the dropdown with "Default (Vanilla)" plus one entry for every soundpack folder.
        void BuildDropdown()
        {
            List<string> packs = new List<string>();
            packs.Add("Default (Vanilla)");

            if (Directory.Exists(SoundManager.soundsFolder))
            {
                foreach (string folder in Directory.GetDirectories(SoundManager.soundsFolder))
                {
                    packs.Add(Path.GetFileName(folder));
                }
            }
            else
            {
                Log.LogWarning("There's no Soundpack folder at " + SoundManager.soundsFolder);
            }

            soundPack = Config.Bind(
                "General",
                "Sound Pack",
                "Default (Vanilla)",
                new ConfigDescription(
                    "Which pack of sounds to use. Changes apply right away.",
                    new AcceptableValueList<string>(packs.ToArray())));
        }
    }
}
