using GPads.Services;

namespace GPads;

public partial class App : Application
{
	private readonly PadPlayerService _padPlayer;

	public App(PadPlayerService padPlayer)
	{
		InitializeComponent();
		_padPlayer = padPlayer;
	}

	protected override Window CreateWindow(IActivationState? activationState)
	{
		var window = new Window(new MainPage()) { Title = "GPads" };

		// Ciclo de vida: pausar los pads al minimizar y reanudarlos al volver.
		window.Stopped += (_, _) => _padPlayer.Pause();
		window.Resumed += (_, _) => _padPlayer.Resume();

		return window;
	}
}
