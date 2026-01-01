using Unity.Entities;
using Unity.Mathematics;

// 天体の速度
public struct CelestialVelocity : IComponentData
{
    public float3 Value;
}

// 天体の質量
public struct CelestialMass : IComponentData
{
    public float Value;
}

// Spwaner のデータ
public struct CelestialSpawner : IComponentData
{
    public Entity PlanetPrefab; // 通常の惑星
    public Entity StarPrefab;   // 追加: 光る星
    public int SpawnCount;

    public float MinRadius;     // 追加: 生成範囲(内側)
    public float MaxRadius;     // 変更: 生成範囲(外側) - 元のRadius

    public float InitialSpeed;
    public float MinMass;
    public float MaxMass;

    public float StarProbability; // 追加: 光る星が出る確率 (0.0 ~ 1.0)
}