using Unity.Entities;
using Unity.Mathematics;
using UnityEngine;

public class CelestialAuthoring : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject PlanetPrefab;
    public GameObject StarPrefab; // 追加: 光る星のプレハブ

    [Header("Spawn Settings")]
    public int SpawnCount = 5000;
    public float MinSpawnRadius = 50f;  // 追加
    public float MaxSpawnRadius = 200f; // 名前変更
    public float InitialSpeed = 5f;

    [Header("Mass & Size")]
    public float MinMass = 0.2f;
    public float MaxMass = 5.0f;
    [Range(0f, 1f)]
    public float StarProbability = 0.05f; // 追加: 5%の確率で光る

    [Header("Planet Settings")]
    public float Mass = 1.0f;

    class Baker : Baker<CelestialAuthoring>
    {
        public override void Bake(CelestialAuthoring authoring)
        {
            var entity = GetEntity(TransformUsageFlags.Dynamic);

            if (authoring.PlanetPrefab != null && authoring.StarPrefab != null)
            {
                AddComponent(entity, new CelestialSpawner
                {
                    PlanetPrefab = GetEntity(authoring.PlanetPrefab, TransformUsageFlags.Dynamic),
                    StarPrefab = GetEntity(authoring.StarPrefab, TransformUsageFlags.Dynamic), // 追加
                    SpawnCount = authoring.SpawnCount,
                    MinRadius = authoring.MinSpawnRadius, // 追加
                    MaxRadius = authoring.MaxSpawnRadius,
                    InitialSpeed = authoring.InitialSpeed,
                    MinMass = authoring.MinMass,
                    MaxMass = authoring.MaxMass,
                    StarProbability = authoring.StarProbability // 追加
                });
            }
            // 2. Prefab 設定がない場合は, 個々の天体として扱う
            else
            {
                AddComponent(entity, new CelestialVelocity { Value = float3.zero });
                AddComponent(entity, new CelestialMass { Value = authoring.Mass });
            }
        }
    }
}