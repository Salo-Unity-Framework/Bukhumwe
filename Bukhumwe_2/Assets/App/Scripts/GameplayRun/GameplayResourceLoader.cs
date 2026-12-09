using Cysharp.Threading.Tasks;
using Salo.Infrastructure;
using System;
using UnityEngine;

/// <summary>
/// This loader is part of the GameplayRun prefab. It loads assets for the run.
/// This is to showcase how scene loaders can be used to load heavier assets.
/// </summary>
public class GameplayResourceLoader : SceneResourceLoaderBase
{
    public override async UniTask LoadAsync()
    {
        await loadEnemyAsync();
        await loadScorePopupAsync();
    }

    private async UniTask loadEnemyAsync()
    {
        var enemyPrefab = await AppSOHolder.Instance.RunConfig.EnemyPrefabReference.LoadComponentAsync<Enemy>();

        // The run can't work without it, so fail the scene load
        if (null == enemyPrefab) throw new InvalidOperationException("[GameplayResourceLoader] Error loading Enemy prefab");

        // The loaded prefab can now be Instantiated when needed
        AppSOHolder.Instance.RunRuntimeData.LoadedEnemyPrefab = enemyPrefab;

        // Initialize and warmup the enemy pool
        await EnemyPooler.Instance.InitializeAsync();
    }

    private async UniTask loadScorePopupAsync()
    {
        var scorePopupPrefab = await AppSOHolder.Instance.RunConfig.ScorePopupReference.LoadComponentAsync<ScorePopup>();

        // Every enemy hit gets a popup from the pool, so fail the scene load
        if (null == scorePopupPrefab) throw new InvalidOperationException("[GameplayResourceLoader] Error loading ScorePopup prefab");

        // The loaded prefab can now be Instantiated when needed
        AppSOHolder.Instance.RunRuntimeData.LoadedScorePopupPrefab = scorePopupPrefab;

        // Initialize and warmup the pool
        await ScorePopupPooler.Instance.InitializeAsync();
    }

    public override UniTask UnloadAsync()
    {
        var runConfig = AppSOHolder.Instance.RunConfig;
        var runRuntimeData = AppSOHolder.Instance.RunRuntimeData;

        // Clear them first, or in a build they hold destroyed prefabs once their bundles unload
        runRuntimeData.LoadedEnemyPrefab = null;
        runRuntimeData.LoadedScorePopupPrefab = null;

        // Releases a failed load too, so the reference can load again. Invalid if it never loaded
        if (runConfig.EnemyPrefabReference.IsValid()) runConfig.EnemyPrefabReference.ReleaseAsset();
        if (runConfig.ScorePopupReference.IsValid()) runConfig.ScorePopupReference.ReleaseAsset();

        return UniTask.CompletedTask;
    }

    // Debug force release memory
    [NaughtyAttributes.Button]
    private void debugGCCollect()
    {
        System.GC.Collect();
        Resources.UnloadUnusedAssets();
    }
}
