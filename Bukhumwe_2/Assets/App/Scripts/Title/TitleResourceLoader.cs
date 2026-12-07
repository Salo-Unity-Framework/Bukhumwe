using Cysharp.Threading.Tasks;
using Salo.Infrastructure;
using System;
using UnityEngine;

/// <summary>
/// Part of the TitleSceneManager prefab, this
/// loads resources for the title scene.
/// </summary>
public class TitleResourceLoader : SceneResourceLoaderBase
{
    [SerializeField] private TitleEnemyHandler titleEnemyHandler; // to assign loaded enemy

    public async override UniTask LoadAsync()
    {
        var enemyPrefab = await AppSOHolder.Instance.RunConfig.EnemyPrefabReference.LoadComponentAsync<Enemy>();

        // The player starts a run by hitting this enemy, so fail the scene load
        if (null == enemyPrefab) throw new InvalidOperationException("[TitleResourceLoader] Error loading Enemy prefab");

        titleEnemyHandler.SetLoadedEnemyPrefab(enemyPrefab);
    }

    public override UniTask UnloadAsync()
    {
        // Releases a failed load too, so the reference can load again. Invalid if it never loaded
        var enemyPrefabReference = AppSOHolder.Instance.RunConfig.EnemyPrefabReference;
        if (enemyPrefabReference.IsValid()) enemyPrefabReference.ReleaseAsset();

        return UniTask.CompletedTask;
    }
}
