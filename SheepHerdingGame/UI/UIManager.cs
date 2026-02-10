using System.Windows.Forms;
using SheepHerdingGame.Logic;

namespace SheepHerdingGame.UI;

public class UIManager
{
    private Label _lblLevel;
    private Label _lblTarget;
    private Label _lblLive;
    private Label _lblDeath;

    public UIManager(Label level, Label target, Label live, Label death)
    {
        _lblLevel = level;
        _lblTarget = target;
        _lblLive = live;
        _lblDeath = death;
    }

    public void RefreshHUD(int level, int target, int live, int death)
    {
        _lblLevel.Text = $"Level: {level}";
        _lblTarget.Text = $"Target: {target}";
        _lblLive.Text = $"Live: {live}";
        _lblDeath.Text = $"Death: {death}";
    }

    public void ShowModal(string message, string buttonText, Action onButtonClick)
    {
        Form modal = new Form();
        modal.Size = new Size(300, 200);
        modal.Text = "Game Status";
        modal.StartPosition = FormStartPosition.CenterParent;
        modal.FormBorderStyle = FormBorderStyle.FixedDialog;
        modal.MaximizeBox = false;
        modal.MinimizeBox = false;

        Label lbl = new Label();
        lbl.Text = message;
        lbl.TextAlign = ContentAlignment.MiddleCenter;
        lbl.Dock = DockStyle.Top;
        lbl.Height = 100;
        modal.Controls.Add(lbl);

        Button btn = new Button();
        btn.Text = buttonText;
        btn.Dock = DockStyle.Bottom;
        btn.Height = 50;
        btn.Click += (s, e) => {
            modal.Close();
            onButtonClick();
        };
        modal.Controls.Add(btn);

        modal.ShowDialog();
    }
}
