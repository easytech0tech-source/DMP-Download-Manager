using System.Windows;

namespace DMP.UI
{
    public partial class App : Application
    {
        [System.STAThread]
        public static void Main()
        {
            App app = new App();
            app.InitializeComponent();
            app.Run(new MainWindow());
        }
    }
}