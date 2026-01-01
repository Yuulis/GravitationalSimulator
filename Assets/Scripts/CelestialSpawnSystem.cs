using Unity.Burst;
using Unity.Entities;
using Unity.Collections;
using Unity.Mathematics;
using Unity.Transforms;

[BurstCompile]
public partial struct CelestialSpawnSystem : ISystem
{
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<CelestialSpawner>();
    }

    [BurstCompile]
    public void OnUpdate(ref SystemState state)
    {
        var spawner = SystemAPI.GetSingleton<CelestialSpawner>();
        var ecb = new EntityCommandBuffer(Allocator.Temp);
        var random = new Random((uint)SystemAPI.Time.ElapsedTime + 1234);

        for (int i = 0; i < spawner.SpawnCount; i++)
        {
            // --- 1. 確率で光る星か普通の惑星かを決める ---
            bool isStar = random.NextFloat() < spawner.StarProbability;
            Entity entityToSpawn = isStar ? spawner.StarPrefab : spawner.PlanetPrefab;

            var newEntity = ecb.Instantiate(entityToSpawn);

            // --- 2. ドーナツ状の範囲に配置 ---
            // MinRadius ~ MaxRadius の間で距離を決める
            float dist = random.NextFloat(spawner.MinRadius, spawner.MaxRadius);
            float angle = random.NextFloat(0, math.PI * 2);

            float x = math.cos(angle) * dist;
            float z = math.sin(angle) * dist;
            float y = random.NextFloat(-2.0f, 2.0f); // 厚み

            float3 pos = new float3(x, y, z);

            // --- 3. 速度計算 (公転) ---
            float3 tangent = math.normalize(math.cross(math.up(), pos));
            float speedVariation = random.NextFloat(0.8f, 1.2f);
            float3 vel = tangent * spawner.InitialSpeed * speedVariation;

            // --- 4. 質量とサイズ ---
            float mass = random.NextFloat(spawner.MinMass, spawner.MaxMass);

            // もし光る星なら、少し重く大きくするなどの味付けも可能
            if (isStar) mass *= 2.0f;

            ecb.SetComponent(newEntity, new CelestialVelocity { Value = vel });
            ecb.SetComponent(newEntity, new CelestialMass { Value = mass });

            // ★サイズ調整: 全体を 0.3倍 して小さくする
            // 質量と見た目の大きさは比例させたまま、係数で小さくします
            float baseScaleMultiplier = 0.3f;
            float scale = mass * baseScaleMultiplier;

            ecb.SetComponent(newEntity, LocalTransform.FromPosition(pos).WithScale(scale));
        }

        ecb.Playback(state.EntityManager);
        ecb.Dispose();
        state.Enabled = false;
    }
}