namespace AlvorPong;

/// <summary>Owns the app-wide audio mixer and embedded one-shot sound effects.</summary>
[App]
public class AppAudio(Ma ma) : IDisposable
{
    private const int VoicesPerSound = 4;
    private const int SoundCount = (int)AppSound.MatchLoss + 1;

    private readonly AudioMixer mixer = new(ma);
    private readonly byte[]?[] clipBytes = new byte[]?[SoundCount];
    private readonly AudioVoice?[] voices = new AudioVoice?[SoundCount * VoicesPerSound];
    private readonly int[] nextVoices = new int[SoundCount];
    private bool enabled;
    private bool disposed;

    /// <summary>Initializes the mixer and loads all embedded WAV resources.</summary>
    public void Load()
    {
        if (enabled || disposed)
            return;

        if (!mixer.TryOpen(out _))
            return;

        enabled = true;
        var assembly = typeof(AppAudio).Assembly;

        for (var sound = 0; sound < SoundCount; sound++)
        {
            var resourceName = $"Audio/{(AppSound)sound}.wav";

            if (assembly.GetManifestResourceInfo(resourceName) != null)
                clipBytes[sound] = MemoryPcmStream.ReadEmbeddedResource(assembly, resourceName);
        }
    }

    /// <summary>Plays a sound on its next round-robin voice.</summary>
    public void Play(AppSound sound)
    {
        if (!enabled || disposed)
            return;

        var soundIndex = (int)sound;
        var data = clipBytes[soundIndex];

        if (data == null)
            return;

        var next = nextVoices[soundIndex];
        nextVoices[soundIndex] = (next + 1) % VoicesPerSound;
        var slot = soundIndex * VoicesPerSound + next;
        var voice = voices[slot] ??= mixer.CreateVoice();
        voice.TryPlayMemory(data, ".wav", AudioPlayOptions.OneShot(Volume(sound)), out _);
    }

    /// <summary>Stops and frees all voices and the audio mixer.</summary>
    public void Dispose()
    {
        if (disposed)
            return;

        disposed = true;

        for (var i = 0; i < voices.Length; i++)
        {
            voices[i]?.Dispose();
            voices[i] = null;
        }

        mixer.Dispose();
        enabled = false;
    }

    private static float Volume(AppSound sound) => sound switch
    {
        AppSound.MenuMove => 0.35f,
        AppSound.CountdownTick => 0.45f,
        AppSound.WallBounce => 0.55f,
        AppSound.PaddleHit => 0.65f,
        AppSound.PaddleSlice => 0.7f,
        AppSound.PointScored => 0.75f,
        AppSound.MatchWin => 0.78f,
        AppSound.MatchLoss => 0.72f,
        _ => 0.6f,
    };
}
