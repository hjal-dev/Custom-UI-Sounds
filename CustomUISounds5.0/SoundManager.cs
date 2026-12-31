using EFT.UI;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEngine;

namespace CustomUISounds
{
    static class SoundManager
    {
        class Sound
        {
            public float[] data;
            public int channels;
            public int frequency;
            public AudioClip clip;
        }

        // All the sounds are loaded, one soundfile per name (like "ButtonClick", "BackpackOpen/Close"). This patch will read this.
        static Dictionary<EUISoundType, Sound> sounds = new Dictionary<EUISoundType, Sound>();

        // The "Sounds" folder are next to the dll. Every folder inside it is a soundpack.
        public static string soundsFolder = Path.Combine(Path.GetDirectoryName(typeof(Plugin).Assembly.Location), "Sounds");

        // Reads every sound file in the selected soundpack. Any missing files will just get skipped and play the original soundfile instead of being completely silent.
        public static void LoadPack(string pack)
        {
            sounds.Clear();

            if (pack == "Default (Vanilla)")
            {
                Plugin.Log.LogInfo("Using EFT own soundfiles.");
                return;
            }

            string folder = Path.Combine(soundsFolder, pack);
            if (!Directory.Exists(folder))
            {
                Plugin.Log.LogWarning("Can't find the soundpack folder: " + folder);
                return;
            }

            foreach (EUISoundType name in Enum.GetValues(typeof(EUISoundType)))
            {
                string file = Path.Combine(folder, name + ".wav");
                if (!File.Exists(file))
                {
                    continue;
                }

                try
                {
                    sounds[name] = ReadWav(file);
                    Plugin.Log.LogInfo("Loaded " + Path.GetFileName(file));
                }
                catch (Exception e)
                {
                    Plugin.Log.LogWarning("Couldn't read " + file + " (" + e.Message + ")");
                }
            }

            Plugin.Log.LogInfo("Loaded " + sounds.Count + " sounds from " + pack);
        }

        public static AudioClip GetClip(EUISoundType name)
        {
            Sound sound;
            if (!sounds.TryGetValue(name, out sound))
            {
                return null;
            }

            // clip == null: it never built one. clip.samples == 0: the game will throw it away wiii.
            if (sound.clip == null || sound.clip.samples == 0)
            {
                sound.clip = AudioClip.Create(name.ToString(), sound.data.Length / sound.channels, sound.channels, sound.frequency, false);
                sound.clip.SetData(sound.data, 0);
            }

            return sound.clip;
        }

        public static void OnAudioReset(bool deviceWasChanged)
        {
            foreach (Sound sound in sounds.Values)
            {
                sound.clip = null;
            }
        }

        static Sound ReadWav(string file)
        {
            using BinaryReader reader = new BinaryReader(File.OpenRead(file));
            reader.BaseStream.Position = 12;
            Sound sound = new Sound();

            while (reader.BaseStream.Position + 8 <= reader.BaseStream.Length)
            {
                string chunk = Encoding.ASCII.GetString(reader.ReadBytes(4));
                byte[] bytes = reader.ReadBytes(reader.ReadInt32());

                if (chunk == "fmt ")
                {
                    if (BitConverter.ToInt16(bytes, 0) != 1 || BitConverter.ToInt16(bytes, 14) != 16)
                    {
                        throw new InvalidDataException("it needs to be a 16-bit PCM .wav");
                    }

                    sound.channels = BitConverter.ToInt16(bytes, 2);
                    sound.frequency = BitConverter.ToInt32(bytes, 4);
                }
                else if (chunk == "data" && sound.channels > 0 && bytes.Length > 1)
                {
                    sound.data = new float[bytes.Length / 2];
                    for (int i = 0; i < sound.data.Length; i++)
                    {
                        sound.data[i] = BitConverter.ToInt16(bytes, i * 2) / 32768f;
                    }
                    return sound;
                }

                reader.BaseStream.Position += bytes.Length % 2;
            }

            throw new InvalidDataException("there's no sound in it");
        }
    }
}
