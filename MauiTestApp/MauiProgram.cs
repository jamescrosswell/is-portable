using Microsoft.Extensions.Logging;

namespace MauiTestApp;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			// Add this section anywhere on the builder:
			.UseSentry(options =>
			{
				// The DSN is the only required setting.
				#error Replace the following DSN with your own.
				options.Dsn = "<DSN>";
				options.Debug = true;
				options.SendDefaultPii = true;
			})
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
