using System.Windows.Forms;
using SheepHerdingGame.Logic;
using SheepHerdingGame.Models;
using SheepHerdingGame.UI;

namespace SheepHerdingGame;

public partial class MainForm : Form
{
    private GameManager? _gameManager;
    private EntityManager? _entityManager;
    private InputHandler? _inputHandler;
    private UIManager? _uiManager;
    private System.Windows.Forms.Timer? _gameTimer;

    private Label _lblLevel = new();
    private Label _lblTarget = new();
    private Label _lblLive = new();
    private Label _lblDeath = new();

    public MainForm()
    {
        InitializeComponent();
        SetupHUD();
        InitializeGame();
    }

    private void SetupHUD()
    {
        _lblLevel.Location = new System.Drawing.Point(10, 10);
        _lblLevel.AutoSize = true;

        _lblTarget.Location = new System.Drawing.Point(100, 10);
        _lblTarget.AutoSize = true;

        _lblLive.Location = new System.Drawing.Point(200, 10);
        _lblLive.AutoSize = true;

        _lblDeath.Location = new System.Drawing.Point(300, 10);
        _lblDeath.AutoSize = true;

        this.Controls.Add(_lblLevel);
        this.Controls.Add(_lblTarget);
        this.Controls.Add(_lblLive);
        this.Controls.Add(_lblDeath);

        _uiManager = new UIManager(_lblLevel, _lblTarget, _lblLive, _lblDeath);
    }

    private void InitializeGame()
    {
        _entityManager = new EntityManager();
        _inputHandler = new InputHandler();

        // Pass the ShowModal action to GameManager
        _gameManager = new GameManager(_entityManager, this.ClientSize.Width, this.ClientSize.Height, (msg, btn, action) => {
             _gameTimer?.Stop();
             _uiManager?.ShowModal(msg, btn, () => {
                 action();
                 _gameTimer?.Start();
             });
        });

        _gameTimer = new System.Windows.Forms.Timer();
        _gameTimer.Interval = 16;
        _gameTimer.Tick += (s, e) => UpdateGameLoop();

        this.MouseDown += (s, e) => _inputHandler.OnMouseClick(new SheepHerdingGame.Logic.Point(e.X, e.Y), _entityManager.Sheeps, _entityManager.Wolves);
        this.Paint += (s, e) => Render(e.Graphics);

        _gameManager.StartLevel();
        _gameTimer.Start();
    }

    private void UpdateGameLoop()
    {
        if (_gameManager == null) return;

        _gameManager.Update(0.016f);
        _uiManager?.RefreshHUD(_gameManager.CurrentLevel, _gameManager.TargetCount, _gameManager.LiveCount, _gameManager.DeathCount);

        this.Invalidate();
    }

    private void Render(Graphics g)
    {
        if (_entityManager == null) return;

        if (_entityManager.CurrentTargetZone != null)
        {
            g.FillRectangle(Brushes.LightGreen,
                _entityManager.CurrentTargetZone.X,
                _entityManager.CurrentTargetZone.Y,
                _entityManager.CurrentTargetZone.Width,
                _entityManager.CurrentTargetZone.Height);
            g.DrawRectangle(Pens.Green,
                _entityManager.CurrentTargetZone.X,
                _entityManager.CurrentTargetZone.Y,
                _entityManager.CurrentTargetZone.Width,
                _entityManager.CurrentTargetZone.Height);
        }

        foreach (var sheep in _entityManager.Sheeps)
        {
            Brush brush = sheep.IsFleeing ? Brushes.Yellow : Brushes.White;
            g.FillEllipse(brush, sheep.X - 10, sheep.Y - 10, 20, 20);
            g.DrawEllipse(Pens.Black, sheep.X - 10, sheep.Y - 10, 20, 20);
        }

        foreach (var wolf in _entityManager.Wolves)
        {
            Brush brush = wolf.IsFleeing ? Brushes.Orange : Brushes.Gray;
            g.FillEllipse(brush, wolf.X - 12, wolf.Y - 12, 24, 24);
            g.DrawEllipse(Pens.DarkRed, wolf.X - 12, wolf.Y - 12, 24, 24);
        }
    }
}
