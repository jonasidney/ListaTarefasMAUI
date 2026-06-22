using Ex07.Views;
using Ex07.ViewModels;

namespace Ex07;

public partial class AppShell : Shell
{
	public AppShell(MainPage mainPage)
	{
		InitializeComponent();
		SetMainPage(mainPage);
	}

	protected override void OnNavigating(ShellNavigatingEventArgs args)
	{
		base.OnNavigating(args);
	}
}

// Custom shell content factory to resolve dependencies
public partial class AppShell
{
	public void SetMainPage(MainPage mainPage)
	{
		MainShellContent.Content = mainPage;
		MainShellContent.Title = "Home";
		MainShellContent.Route = "MainPage";
	}
}
