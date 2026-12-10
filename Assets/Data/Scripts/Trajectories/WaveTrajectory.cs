using UnityEngine;

[CreateAssetMenu(menuName = "Weapons/Trajectory/Wave")]
public class WaveTrajectory : TrajectoryData
{
    public float amplitude = 1f;
    public float frequency = 5f;
    public bool mirrored;

    public override Vector2 GetVelocity(in ProjectileState s)
    {
        float sign = mirrored ? -1f : 1f;
        float sideSpeed = sign * amplitude * frequency * Mathf.Cos(frequency * s.time);
        return s.forward * s.speed + s.side * sideSpeed;
    }
}
