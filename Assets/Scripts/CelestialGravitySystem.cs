using Unity.Burst;
using Unity.Entities;
using Unity.Collections;
using Unity.Mathematics;
using Unity.Transforms;

[BurstCompile]
public partial struct CelestialGravitySystem : ISystem
{
    public void OnCreate(ref SystemState state)
    {
        state.RequireForUpdate<CelestialVelocity>();
    }

    // FloatMode.Fast: 厳密な浮動小数点規格を無視して高速化する（ごく僅かな誤差は許容）
    [BurstCompile(FloatMode = FloatMode.Fast)]
    public void OnUpdate(ref SystemState state)
    {
        float deltaTime = SystemAPI.Time.DeltaTime;

        // --- 追加: タイムスケールの取得 ---
        // シングルトンがない場合（初期化前など）は 1.0 とする安全策
        float timeScale = 1.0f;
        if (SystemAPI.HasSingleton<SimulationTimeScale>())
        {
            timeScale = SystemAPI.GetSingleton<SimulationTimeScale>().Value;
        }

        // 実質的な経過時間 = デルタタイム * 倍率
        float simDeltaTime = deltaTime * timeScale;
        // -------------------------------

        float G = 1.0f;

        var query = SystemAPI.QueryBuilder().WithAll<LocalTransform, CelestialMass>().Build();
        var allPositions = query.ToComponentDataArray<LocalTransform>(Allocator.TempJob);
        var allMasses = query.ToComponentDataArray<CelestialMass>(Allocator.TempJob);

        var job = new NBodyGravityJob
        {
            DeltaTime = simDeltaTime, // 修正: ここに計算後の時間を渡す
            G = G,
            AllPositions = allPositions,
            AllMasses = allMasses
        };

        state.Dependency = job.ScheduleParallel(state.Dependency);
    }
}

[BurstCompile(FloatMode = FloatMode.Fast)] // ここもFastモード必須
public partial struct NBodyGravityJob : IJobEntity
{
    public float DeltaTime;
    public float G;

    [ReadOnly] public NativeArray<LocalTransform> AllPositions;
    [ReadOnly] public NativeArray<CelestialMass> AllMasses;

    // 読み込み専用変数としてキャッシュしておく（最適化）
    void Execute(ref CelestialVelocity velocity, in LocalTransform myTransform)
    {
        float3 myPos = myTransform.Position;
        float3 acceleration = float3.zero;

        // ループ回数をローカル変数に落とす（境界チェックの省略）
        int count = AllPositions.Length;

        // ソフトニングパラメータ（距離が0に近づきすぎた時の発散防止用定数）
        float epsilon = 0.0001f;

        for (int i = 0; i < count; i++)
        {
            float3 otherPos = AllPositions[i].Position;
            float otherMass = AllMasses[i].Value;

            float3 rVec = otherPos - myPos;

            // 距離の2乗 + イプシロン (ゼロ除算防止のif文を削除するためのテクニック)
            float distSq = math.lengthsq(rVec) + epsilon;

            // 高速な逆平方根計算: 1 / sqrt(distSq)
            // 現代のCPUでは割り算や通常のsqrtより圧倒的に速い
            float invDist = math.rsqrt(distSq);

            // 1 / r^3 を作成
            float invDistCube = invDist * invDist * invDist;

            // 加速度 = G * M * vector * (1/r^3)
            // 重い割り算(/)を掛け算(*)だけで済ませる
            acceleration += rVec * (otherMass * invDistCube);
        }

        velocity.Value += acceleration * (G * DeltaTime);
    }
}