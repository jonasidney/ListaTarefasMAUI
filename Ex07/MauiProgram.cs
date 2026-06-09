using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using Ex07.Interfaces;
using Ex07.Repositories;
using Ex07.Services;
using Ex07.ViewModels;
using Ex07.Views;

namespace Ex07;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.UseMauiCommunityToolkit()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

		builder.Services.AddSingleton<ITarefaRepository, TarefaRepository>();
		builder.Services.AddSingleton<IErrorHandler, ErrorHandlerService>();
		builder.Services.AddSingleton<DebounceService>();
		builder.Services.AddSingleton<MainViewModel>();
		builder.Services.AddSingleton<MainPage>();
		builder.Services.AddSingleton<AppShell>();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}
