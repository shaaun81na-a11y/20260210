namespace SheepHerdingGame.Models;

public class Wolf : Entity
{
    public Wolf(float x, float y, float speed) : base(x, y, speed)
    {
    }

    public void Update(float deltaTime, int screenWidth, int screenHeight, TargetZone? targetZone)
    {
        float prevX = X;
        float prevY = Y;

        base.Update(deltaTime, screenWidth, screenHeight);

        if (targetZone != null && targetZone.Contains(X, Y))
        {
            // Cannot enter target zone
            X = prevX;
            Y = prevY;
            SetRandomDirection();
        }
    }
}
