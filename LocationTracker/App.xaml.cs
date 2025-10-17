using LocationTracker.Views;

public partial class App : Application
{
	public App(HeatMapPage mapPage)
	{
		InitializeComponent();
		MainPage = new NavigationPage(mapPage);
	}
}
