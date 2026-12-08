using Cysharp.Threading.Tasks;
using Salo.Infrastructure;
using UnityEngine;
using UnityEngine.Pool;

/// <summary>
/// Part of the GameplayRun prefab, this handles enemy pooling.
/// It is a part of the scene loading process.
/// </summary>
public class EnemyPooler : StaticInstanceOf<EnemyPooler>
{
    private ObjectPool<Enemy> pool;

    private const int DEFAULT_CAPACITY = 10;

    public Enemy Get() => pool.Get();
    public void Release(Enemy enemy) => pool.Release(enemy);

    // This should be called after loading in the Enemy prefab
    public async UniTask InitializeAsync()
    {
        var prefab = AppSOHolder.Instance.RunRuntimeData.LoadedEnemyPrefab;

        pool = new ObjectPool<Enemy>(
            createFunc: () => createEnemy(prefab),
            actionOnRelease: releaseEnemy,
            actionOnDestroy: e => Destroy(e.gameObject),
            collectionCheck: Application.isEditor, // Safety check during development
            defaultCapacity: DEFAULT_CAPACITY, // 10
            maxSize: 25
        );

        await warmUpAsync();
    }

    // Enemies wait inactive in the pool. Enemy.Launch activates
    // each one once it's been placed where it spawns
    private Enemy createEnemy(Enemy prefab)
    {
        var enemy = Instantiate(prefab);
        enemy.gameObject.SetActive(false);
        return enemy;
    }

    private void releaseEnemy(Enemy enemy)
    {
        enemy.gameObject.SetActive(false);
    }

    private async UniTask warmUpAsync()
    {
        var enemies = new Enemy[DEFAULT_CAPACITY];

        for (int i = 0; i < DEFAULT_CAPACITY; i++)
        {
            enemies[i] = pool.Get();

            // Carries on in the next frame once this frame's loading budget is spent
            await FrameLoadBudgeter.YieldIfSpentAsync();
        }

        for (int i = 0; i < DEFAULT_CAPACITY; i++)
        {
            pool.Release(enemies[i]);
        }
    }
}
