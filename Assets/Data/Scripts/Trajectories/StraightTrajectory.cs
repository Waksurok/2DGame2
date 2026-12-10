using UnityEngine;

[CreateAssetMenu(menuName = "Weapons/Trajectory/Straight")]
public class StraightTrajectory : TrajectoryData
{
    public override Vector2 GetVelocity(in ProjectileState s) => s.forward * s.speed;
}