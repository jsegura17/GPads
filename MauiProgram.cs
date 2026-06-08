using GPads.Services;
using Microsoft.Extensions.Logging;
using Plugin.Maui.Audio;

namespace GPads;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
			});

		builder.Services.AddMauiBlazorWebView();

		// Audio de fondo (pads) — singleton para que el estado de reproducción
		// se comparta entre toda la app.
		builder.Services.AddSingleton(AudioManager.Current);
		builder.Services.AddSingleton<PadPlayerService>();

#if DEBUG
		builder.Services.AddBlazorWebViewDeveloperTools();
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
