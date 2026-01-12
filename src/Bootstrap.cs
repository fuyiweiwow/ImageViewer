using ImageViewer.Views;
using Prism.Ioc;
using Prism.Unity;
using System.Windows;

namespace ImageViewer
{
    internal class Bootstrap : PrismBootstrapper
    {
        protected override DependencyObject CreateShell()
        {
            var window = Container.Resolve<MainWindow>();
            return window;
        }

        protected override void RegisterTypes(IContainerRegistry containerRegistry)
        {

        }
    }
}
