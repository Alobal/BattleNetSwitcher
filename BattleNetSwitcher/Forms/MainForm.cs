using System.Drawing;
using System.Windows.Forms;

namespace BattleNetSwitcher.Forms;

internal sealed class MainForm : Form
{
    public MainForm()
    {
        Text = "战网账号切换";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(680, 560);
        MinimumSize = new Size(620, 520);
        Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);

        var tabs = new TabControl { Dock = DockStyle.Fill, Padding = new Point(14, 6) };
        var accounts = new TabPage("账号切换") { UseVisualStyleBackColor = true };
        accounts.Controls.Add(new AccountPanel { Dock = DockStyle.Fill });
        var settings = new TabPage("设置") { UseVisualStyleBackColor = true };
        settings.Controls.Add(new SettingsPanel { Dock = DockStyle.Fill });
        tabs.TabPages.Add(accounts);
        tabs.TabPages.Add(settings);
        Controls.Add(tabs);
    }
}
