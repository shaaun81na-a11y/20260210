using System;
using System.Collections.Generic;
using SheepHerdingGame.Models;

namespace SheepHerdingGame.Logic;

public struct Point
{
    public float X;
    public float Y;
    public Point(float x, float y) { X = x; Y = y; }
}

public class InputHandler
{
    private const float ClickRadius = 30f;
    private const float NearRadius = 150f;

    public void OnMouseClick(Point clickPos, List<Sheep> sheeps, List<Wolf> wolves)
    {
        foreach (var sheep in sheeps)
        {
            ApplyRepelForce(sheep, clickPos);
        }
        foreach (var wolf in wolves)
        {
            ApplyRepelForce(wolf, clickPos);
        }
    }

    public float CalculateDistance(Point p1, Point p2)
    {
        float dx = p1.X - p2.X;
        float dy = p1.Y - p2.Y;
        return (float)Math.Sqrt(dx * dx + dy * dy);
    }

    public void ApplyRepelForce(Entity entity, Point clickPos)
    {
        Point entityPos = new Point(entity.X, entity.Y);
        float distance = CalculateDistance(entityPos, clickPos);

        if (distance < ClickRadius)
        {
            entity.FleeRandom(1.0f);
        }
        else if (distance < NearRadius)
        {
            float dx = entity.X - clickPos.X;
            float dy = entity.Y - clickPos.Y;
            if (distance > 0)
            {
                entity.Flee(1.0f, dx / distance, dy / distance);
            }
        }
    }
}
