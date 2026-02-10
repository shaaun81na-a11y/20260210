using Xunit;
using SheepHerdingGame.Models;
using SheepHerdingGame.Logic;

namespace SheepHerdingGame.Tests;

public class GameLogicTests
{
    [Fact]
    public void SheepFlee_IncreasesSpeed()
    {
        var sheep = new Sheep(100, 100, 50);
        float originalSpeed = sheep.Speed;

        sheep.FleeRandom(1.0f);

        Assert.Equal(originalSpeed * 2, sheep.Speed);
        Assert.True(sheep.IsFleeing);
    }

    [Fact]
    public void WolfSheepCollision_IncrementsDeathCount()
    {
        var em = new EntityManager();
        var zone = new TargetZone { X = 500, Y = 500, Width = 100, Height = 100 };
        em.SpawnEntities(1, 1000, 1000, zone);

        em.Sheeps.Clear();
        var sheep = new Sheep(100, 100, 50);
        em.Sheeps.Add(sheep);

        var wolf = new Wolf(100, 100, 50);
        em.Wolves.Add(wolf);

        int deaths = em.HandleCollision();

        Assert.Equal(1, deaths);
        Assert.Empty(em.Sheeps);
    }

    [Fact]
    public void LevelSpawning_CorrectCounts()
    {
        var em = new EntityManager();
        var zone = new TargetZone { X = 500, Y = 500, Width = 100, Height = 100 };

        em.SpawnEntities(1, 1000, 1000, zone);
        Assert.Equal(2, em.Sheeps.Count);
        Assert.Empty(em.Wolves);

        em.SpawnEntities(5, 1000, 1000, zone);
        Assert.Equal(6, em.Sheeps.Count);
        Assert.Single(em.Wolves);

        em.SpawnEntities(10, 1000, 1000, zone);
        Assert.Equal(10, em.Sheeps.Count);
        Assert.Equal(5, em.Wolves.Count);
    }

    [Fact]
    public void GameManager_ClearCondition()
    {
        var em = new EntityManager();
        bool modalShown = false;
        var gm = new GameManager(em, 1000, 1000, (msg, btn, action) => { modalShown = true; });
        gm.StartLevel();

        foreach(var sheep in em.Sheeps)
        {
            sheep.X = em.CurrentTargetZone.X + 5;
            sheep.Y = em.CurrentTargetZone.Y + 5;
        }

        gm.Update(0.016f);

        Assert.True(gm.IsLevelCleared);
        Assert.True(modalShown);
    }

    [Fact]
    public void GameManager_GameOverCondition()
    {
        var em = new EntityManager();
        bool modalShown = false;
        var gm = new GameManager(em, 1000, 1000, (msg, btn, action) => { modalShown = true; });
        gm.StartLevel();

        var sheep = em.Sheeps[0];
        var wolf = new Wolf(sheep.X, sheep.Y, 50);
        em.Wolves.Add(wolf);

        gm.Update(0.016f);

        Assert.Equal(1, gm.DeathCount);
        Assert.True(gm.IsGameOver);
        Assert.True(modalShown);
    }

    [Fact]
    public void InputHandler_CalculatesDistance()
    {
        var ih = new InputHandler();
        var p1 = new Logic.Point(0, 0);
        var p2 = new Logic.Point(3, 4);
        Assert.Equal(5, ih.CalculateDistance(p1, p2));
    }
}
