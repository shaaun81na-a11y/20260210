using System;
using System.Collections.Generic;
using System.Linq;
using SheepHerdingGame.Models;

namespace SheepHerdingGame.Logic;

public class EntityManager
{
    public List<Sheep> Sheeps { get; } = new();
    public List<Wolf> Wolves { get; } = new();
    public TargetZone? CurrentTargetZone { get; private set; }

    public void SpawnEntities(int level, int screenWidth, int screenHeight, TargetZone targetZone)
    {
        Sheeps.Clear();
        Wolves.Clear();
        CurrentTargetZone = targetZone;

        int sheepCount = Math.Min(level + 1, 10);
        Random random = new Random();

        for (int i = 0; i < sheepCount; i++)
        {
            float x, y;
            do
            {
                x = (float)random.NextDouble() * screenWidth;
                y = (float)random.NextDouble() * screenHeight;
            } while (targetZone.Contains(x, y));

            Sheeps.Add(new Sheep(x, y, 100.0f)); // 100 pixels per second as normal speed
        }

        if (level >= 5)
        {
            int wolfCount = Math.Min(level - 4, 5);
            float wolfSpeed = 100.0f;
            if (level > 10)
            {
                wolfSpeed += (level - 10) * 0.1f; // Increase speed by 0.1 per level after 10
            }

            for (int i = 0; i < wolfCount; i++)
            {
                 float x, y;
                do
                {
                    x = (float)random.NextDouble() * screenWidth;
                    y = (float)random.NextDouble() * screenHeight;
                } while (targetZone.Contains(x, y));

                Wolves.Add(new Wolf(x, y, wolfSpeed));
            }
        }
    }

    public void UpdatePositions(float deltaTime, int screenWidth, int screenHeight)
    {
        foreach (var sheep in Sheeps)
        {
            sheep.Update(deltaTime, screenWidth, screenHeight, CurrentTargetZone);
        }

        foreach (var wolf in Wolves)
        {
            wolf.Update(deltaTime, screenWidth, screenHeight, CurrentTargetZone);
        }
    }

    public int HandleCollision()
    {
        int deaths = 0;
        List<Sheep> toRemove = new();

        foreach (var wolf in Wolves)
        {
            foreach (var sheep in Sheeps)
            {
                float dx = wolf.X - sheep.X;
                float dy = wolf.Y - sheep.Y;
                float distanceSq = dx * dx + dy * dy;
                if (distanceSq < 400) // Collision radius 20 pixels
                {
                    if (!toRemove.Contains(sheep))
                    {
                        toRemove.Add(sheep);
                        deaths++;
                    }
                }
            }
        }

        foreach (var sheep in toRemove)
        {
            Sheeps.Remove(sheep);
        }

        return deaths;
    }

    public int GetLiveCount()
    {
        return Sheeps.Count(s => s.IsInTargetZone);
    }
}
