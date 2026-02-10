namespace SheepHerdingGame.Models;

public class Sheep : Entity
{
    public bool IsInTargetZone { get; set; }

    public Sheep(float x, float y, float speed) : base(x, y, speed)
    {
    }

    public void Update(float deltaTime, int screenWidth, int screenHeight, TargetZone? targetZone)
    {
        base.Update(deltaTime, screenWidth, screenHeight);

        if (targetZone != null && targetZone.Contains(X, Y))
        {
            IsInTargetZone = true;
        }

        if (IsInTargetZone && targetZone != null)
        {
            // Keep sheep inside target zone
            if (X < targetZone.X) { X = targetZone.X; DirectionX = Math.Abs(DirectionX); }
            if (X > targetZone.X + targetZone.Width) { X = targetZone.X + targetZone.Width; DirectionX = -Math.Abs(DirectionX); }
            if (Y < targetZone.Y) { Y = targetZone.Y; DirectionY = Math.Abs(DirectionY); }
            if (Y > targetZone.Y + targetZone.Height) { Y = targetZone.Y + targetZone.Height; DirectionY = -Math.Abs(DirectionY); }
        }
    }
}
