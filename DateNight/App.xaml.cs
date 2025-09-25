using DateNight.Models;
namespace DateNight;

public partial class App : Application
{
    public static DateCalculator dateCalc = new DateCalculator();
    public App()
    {
        InitializeComponent();

        MainPage = new AppShell();
    }
}