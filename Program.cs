using FoundryTui;
using Terminal.Gui.App;

namespace FoundryTui;

internal partial class Program
{
    private static async Task<int> Main(string[] args)
    {

        using (var p = Application.Create())
        {

            p.Init();

            var m = new Machine();
            var w = new MainWindow(m);

            var _ = m.LoadAsync(w);

            p.Run(w);
            m.Stop = true;

        }

        return 0;
    }
}