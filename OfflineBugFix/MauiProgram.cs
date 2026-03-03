using Microsoft.Extensions.Logging;
using OfflineBugFix.Data;
using OfflineBugFix.Services;
using OfflineBugFix.ViewModels;

namespace OfflineBugFix;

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
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

		builder.Services.AddSingleton<ReminderDatabase>();
		builder.Services.AddSingleton<IReminderRepository, ReminderRepository>();
		builder.Services.AddSingleton<IReminderService, ReminderService>();
		builder.Services.AddTransient<MainPageViewModel>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
