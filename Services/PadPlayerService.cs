using GPads.Models;
using Plugin.Maui.Audio;

namespace GPads.Services;

/// <summary>
/// Maneja la reproducción de los pads de fondo. Garantiza que solo suene
/// <b>un</b> pad a la vez, en loop continuo, y expone el estado para que la UI
/// (Blazor) pueda reflejar qué pad está activo. Registrado como singleton.
/// </summary>
public sealed class PadPlayerService : IAsyncDisposable
{
    private readonly IAudioManager _audioManager;
    private IAudioPlayer? _player;
    private double _volume = 0.85;

    /// <summary>Id del pad sonando actualmente, o null si no hay ninguno.</summary>
    public string? CurrentPadId { get; private set; }

    public bool IsPlaying => _player?.IsPlaying ?? false;

    /// <summary>Se dispara cada vez que cambia el estado (play/stop/volumen).</summary>
    public event Action? StateChanged;

    public PadPlayerService(IAudioManager audioManager) => _audioManager = audioManager;

    /// <summary>Volumen del pad (0.0 – 1.0).</summary>
    public double Volume
    {
        get => _volume;
        set
        {
            _volume = Math.Clamp(value, 0d, 1d);
            if (_player is not null)
                _player.Volume = _volume;
            StateChanged?.Invoke();
        }
    }

    /// <summary>
    /// Alterna un pad: si ya está sonando lo detiene (doble tap), si no, lo reproduce.
    /// </summary>
    public async Task ToggleAsync(Pad pad)
    {
        if (CurrentPadId == pad.Id)
        {
            Stop();
            return;
        }

        await PlayAsync(pad);
    }

    /// <summary>Reproduce un pad en loop, deteniendo cualquier otro que esté sonando.</summary>
    public async Task PlayAsync(Pad pad)
    {
        DisposePlayer();

        // El stream del paquete de la app no es seekable en Android; Plugin.Maui.Audio
        // se encarga de copiarlo internamente para poder hacer loop.
        var stream = await FileSystem.OpenAppPackageFileAsync(pad.FileName);
        _player = _audioManager.CreatePlayer(stream);
        _player.Loop = true;
        _player.Volume = _volume;
        _player.Play();

        CurrentPadId = pad.Id;
        StateChanged?.Invoke();
    }

    /// <summary>Detiene la reproducción y libera el reproductor.</summary>
    public void Stop()
    {
        DisposePlayer();
        CurrentPadId = null;
        StateChanged?.Invoke();
    }

    /// <summary>Pausa sin perder la posición (usado al minimizar la app).</summary>
    public void Pause() => _player?.Pause();

    /// <summary>Reanuda tras una pausa.</summary>
    public void Resume()
    {
        if (_player is { IsPlaying: false } && CurrentPadId is not null)
            _player.Play();
    }

    private void DisposePlayer()
    {
        if (_player is null)
            return;

        _player.Stop();
        _player.Dispose();
        _player = null;
    }

    public ValueTask DisposeAsync()
    {
        DisposePlayer();
        return ValueTask.CompletedTask;
    }
}
