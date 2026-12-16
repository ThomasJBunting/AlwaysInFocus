using System.Windows;
using WPFApp = System.Windows.Application;

namespace AlwaysInFocus
{
    
    
    
    public partial class App : WPFApp
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            
            this.ShutdownMode = ShutdownMode.OnExplicitShutdown;

            var mw = new MainWindow();

            
            mw.WindowState = WindowState.Minimized;
            mw.ShowInTaskbar = false;
            mw.Hide();

            this.MainWindow = mw;
        }
    }
}
