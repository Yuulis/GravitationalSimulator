using UnityEngine;
using UnityEngine.UI;
using Unity.Entities;

public class SimulationUIController : MonoBehaviour
{
    public Slider speedSlider;

    private EntityManager entityManager;
    private EntityQuery timeScaleQuery;

    void Start()
    {
        // ECSの世界への参照を取得
        entityManager = World.DefaultGameObjectInjectionWorld.EntityManager;

        // データを検索するためのクエリを作成
        timeScaleQuery = entityManager.CreateEntityQuery(typeof(SimulationTimeScale));

        // スライダーの値が変わった時の処理を登録
        if (speedSlider != null)
        {
            speedSlider.onValueChanged.AddListener(OnSliderValueChanged);
        }
    }

    void OnSliderValueChanged(float value)
    {
        // まだECS側にデータが生成されていない場合は無視
        if (timeScaleQuery.IsEmptyIgnoreFilter) return;

        // シングルトンEntityを取得
        var entity = timeScaleQuery.GetSingletonEntity();

        // データを書き換え
        entityManager.SetComponentData(entity, new SimulationTimeScale { Value = value });
    }
}