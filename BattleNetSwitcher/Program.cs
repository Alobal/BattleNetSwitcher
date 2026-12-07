using System;
using System.Windows.Forms;
using BattleNetSwitcher.Forms;

namespace BattleNetSwitcher;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}
