using Unity.Burst;
using Unity.Entities;
using Unity.Mathematics;
using Unity.Transforms;

[BurstCompile]
public partial struct CelestialMovementSystem : ISystem
{
    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        float dt = SystemAPI.Time.DeltaTime;

        // --- 追加: タイムスケールの取得 ---
        if (SystemAPI.HasSingleton<SimulationTimeScale>())
        {
            dt *= SystemAPI.GetSingleton<SimulationTimeScale>().Value;
        }
        // -------------------------------

        foreach (var (transform, velocity) in SystemAPI.Query<RefRW<LocalTransform>, RefRO<CelestialVelocity>>())
        {
            transform.ValueRW.Position += velocity.ValueRO.Value * dt;
        }
    }
}