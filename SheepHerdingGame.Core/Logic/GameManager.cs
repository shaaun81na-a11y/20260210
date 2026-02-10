using System;
using SheepHerdingGame.Models;

namespace SheepHerdingGame.Logic;

public class GameManager
{
    public int CurrentLevel { get; private set; } = 1;
    public int TargetCount { get; private set; }
    public int LiveCount { get; private set; }
    public int DeathCount { get; private set; }
    public int InitialSheepCount { get; private set; }

    public bool IsGameOver { get; private set; }
    public bool IsLevelCleared { get; private set; }

    private EntityManager _entityManager;
    private int _screenWidth;
    private int _screenHeight;
    private Action<string, string, Action>? _showModal;

    public GameManager(EntityManager entityManager, int screenWidth, int screenHeight, Action<string, string, Action>? showModal = null)
    {
        _entityManager = entityManager;
        _screenWidth = screenWidth;
        _screenHeight = screenHeight;
        _showModal = showModal;
    }

    public void StartLevel()
    {
        IsGameOver = false;
        IsLevelCleared = false;
        LiveCount = 0;
        DeathCount = 0;

        InitialSheepCount = Math.Min(CurrentLevel + 1, 10);
        TargetCount = (int)Math.Ceiling(InitialSheepCount * 0.7);

        TargetZone zone = CreateRandomTargetZone();
        _entityManager.SpawnEntities(CurrentLevel, _screenWidth, _screenHeight, zone);
    }

    private TargetZone CreateRandomTargetZone()
    {
        Random random = new Random();
        float areaRatio;
        if (CurrentLevel <= 10)
        {
            areaRatio = (float)(random.NextDouble() * 0.05 + 0.15); // 15% to 20%
        }
        else
        {
            areaRatio = (float)(random.NextDouble() * 0.05 + 0.10); // 10% to 15%
        }

        float totalArea = _screenWidth * _screenHeight;
        float zoneArea = totalArea * areaRatio;

        float width = (float)Math.Sqrt(zoneArea);
        float height = zoneArea / width;

        float aspect = (float)(0.5 + random.NextDouble()); // 0.5 to 1.5
        width *= aspect;
        height /= aspect;

        width = Math.Min(width, _screenWidth * 0.8f);
        height = Math.Min(height, _screenHeight * 0.8f);

        float x = (float)random.NextDouble() * (_screenWidth - width);
        float y = (float)random.NextDouble() * (_screenHeight - height);

        return new TargetZone { X = x, Y = y, Width = width, Height = height };
    }

    public void Update(float deltaTime)
    {
        if (IsGameOver || IsLevelCleared) return;

        _entityManager.UpdatePositions(deltaTime, _screenWidth, _screenHeight);
        DeathCount += _entityManager.HandleCollision();
        LiveCount = _entityManager.GetLiveCount();

        CheckGameState();
    }

    public void CheckGameState()
    {
        if (LiveCount >= TargetCount)
        {
            IsLevelCleared = true;
            OnLevelClear();
        }
        else if (DeathCount >= Math.Ceiling(InitialSheepCount * 0.3))
        {
            IsGameOver = true;
            OnGameOver();
        }
    }

    public void OnLevelClear()
    {
        _showModal?.Invoke("Level Clear!", "Next Level", () => {
            CurrentLevel++;
            StartLevel();
        });
    }

    public void OnGameOver()
    {
        _showModal?.Invoke("Game Over!", "Restart", () => {
            StartLevel();
        });
    }
}
