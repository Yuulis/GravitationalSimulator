using Unity.Entities;
using UnityEngine;

// 速度倍率を保持するデータ
public struct SimulationTimeScale : IComponentData
{
    public float Value;
}

// これをシーンに配置してデータ化する
public class SimulationConfigAuthoring : MonoBehaviour
{
    public float InitialTimeScale = 1.0f;

    class Baker : Baker<SimulationConfigAuthoring>
    {
        public override void Bake(SimulationConfigAuthoring authoring)
        {
            var entity = GetEntity(TransformUsageFlags.None);
            AddComponent(entity, new SimulationTimeScale
            {
                Value = authoring.InitialTimeScale
            });
        }
    }
}