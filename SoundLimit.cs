// SoundLimit: a client-side BepInEx plugin for Nuclear Option (Server Ops for Tomo, 2026-10-28). Tomo: "I might get you to
// help me make a client side fix for that ... that would help with the larger lobbies".
//
// The game ships with Unity's audio limit at 64 sounds playing at once (512 virtual), so in a busy fight every plane's
// engine, guns, missiles, flares and the explosions use up the 64 and Unity drops the quieter sounds. The game never
// touches its audio settings after start-up, so the limit is raised once when the game starts, and again only if the
// sound device changes (plugging in a headset), because that restarts Unity's audio. Still 64 / 512 in game 0.35.
// Unity calls each sound playing at once a "voice". Settings in BepInEx/config/tomo.soundlimit.cfg; the result is written to BepInEx/LogOutput.log.
using BepInEx;
using BepInEx.Configuration;
using UnityEngine;

namespace SoundLimit
{
    [BepInPlugin("tomo.soundlimit", "SoundLimit", "1.0.1")]
    public class SoundLimitPlugin : BaseUnityPlugin
    {
        ConfigEntry<int> _real, _virtual;

        void Awake()
        {
            _real = Config.Bind("Sounds", "AtOnce", 255,
                "Sounds that can play at the same time. The game's own value is 64; Unity's maximum is 255.");
            _virtual = Config.Bind("Sounds", "Tracked", 1024,
                "Sounds the game keeps track of at once, playing or not. The game's own value is 512.");
        }

        // Start, not Awake: the audio system is fully up by the first frame. Reset stops whatever is playing at that
        // moment (the menu music restarts), so it runs once, at the menu, before any flying.
        void Start()
        {
            Apply();
            AudioSettings.OnAudioConfigurationChanged += DeviceChanged;
        }

        void OnDestroy() => AudioSettings.OnAudioConfigurationChanged -= DeviceChanged;

        void DeviceChanged(bool deviceWasChanged)
        {
            if (deviceWasChanged) Apply();
        }

        void Apply()
        {
            var before = AudioSettings.GetConfiguration();
            var cfg = before;
            cfg.numRealVoices = Mathf.Clamp(_real.Value, 1, 255);
            cfg.numVirtualVoices = Mathf.Clamp(_virtual.Value, cfg.numRealVoices, 4095);
            if (before.numRealVoices == cfg.numRealVoices && before.numVirtualVoices == cfg.numVirtualVoices) return;
            bool ok = AudioSettings.Reset(cfg);
            var after = AudioSettings.GetConfiguration();
            Logger.LogInfo($"sounds at once {before.numRealVoices} -> {after.numRealVoices}, tracked {before.numVirtualVoices} -> {after.numVirtualVoices}" +
                           $" (sample rate {after.sampleRate}, buffer {after.dspBufferSize}, speakers {after.speakerMode}){(ok ? "" : ", some settings not applied")}");
        }
    }
}
