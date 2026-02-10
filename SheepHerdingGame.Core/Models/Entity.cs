using System;

namespace SheepHerdingGame.Models;

public abstract class Entity
{
    public float X { get; set; }
    public float Y { get; set; }
    public float Speed { get; set; }
    public float DirectionX { get; set; }
    public float DirectionY { get; set; }

    public bool IsFleeing { get; protected set; }
    public float FleeTimer { get; protected set; }

    public float NormalSpeed { get; set; }
    public float FleeSpeed => NormalSpeed * 2;

    protected static Random Random = new Random();

    public Entity(float x, float y, float speed)
    {
        X = x;
        Y = y;
        NormalSpeed = speed;
        Speed = speed;
        SetRandomDirection();
    }

    public virtual void Update(float deltaTime, int screenWidth, int screenHeight)
    {
        if (IsFleeing)
        {
            FleeTimer -= deltaTime;
            if (FleeTimer <= 0)
            {
                IsFleeing = false;
                Speed = NormalSpeed;
            }
        }

        X += DirectionX * Speed * deltaTime;
        Y += DirectionY * Speed * deltaTime;

        // Bounce off walls
        if (X < 0) { X = 0; DirectionX *= -1; }
        if (X > screenWidth) { X = screenWidth; DirectionX *= -1; }
        if (Y < 0) { Y = 0; DirectionY *= -1; }
        if (Y > screenHeight) { Y = screenHeight; DirectionY *= -1; }
    }

    public void SetRandomDirection()
    {
        double angle = Random.NextDouble() * Math.PI * 2;
        DirectionX = (float)Math.Cos(angle);
        DirectionY = (float)Math.Sin(angle);
    }

    public void Flee(float duration, float dirX, float dirY)
    {
        IsFleeing = true;
        FleeTimer = duration;
        Speed = FleeSpeed;
        DirectionX = dirX;
        DirectionY = dirY;
    }

    public void FleeRandom(float duration)
    {
        SetRandomDirection();
        IsFleeing = true;
        FleeTimer = duration;
        Speed = FleeSpeed;
    }
}
