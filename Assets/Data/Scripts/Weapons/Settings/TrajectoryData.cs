using UnityEngine;

public struct ProjectileState
{
    public Vector2 forward;
    public Vector2 side;
    public Vector2 position;
    public Vector2 velocity;
    public float speed;
    public float time;
}

public abstract class TrajectoryData : ScriptableObject
{
    public abstract Vector2 GetVelocity(in ProjectileState s);
}
