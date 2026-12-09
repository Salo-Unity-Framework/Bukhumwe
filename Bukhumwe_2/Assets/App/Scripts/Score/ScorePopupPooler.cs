using Cysharp.Threading.Tasks;
using Salo.Infrastructure;
using UnityEngine;
using UnityEngine.Pool;

/// <summary>
/// Part of the GameplayRun prefab, this handles ScorePopup object
/// pooling. It is a part of the scene loading process.
/// </summary>
public class ScorePopupPooler : StaticInstanceOf<ScorePopupPooler>
{
    private ObjectPool<ScorePopup> pool;

    private const int DEFAULT_CAPACITY = 10;

    public ScorePopup Get() => pool.Get();
    public void Release(ScorePopup scorePopup) => pool.Release(scorePopup);

    // This should be called after loading in the prefab
    public async UniTask InitializeAsync()
    {
        var prefab = AppSOHolder.Instance.RunRuntimeData.LoadedScorePopupPrefab;

        pool = new ObjectPool<ScorePopup>(
            createFunc: () => Instantiate(prefab),
            actionOnGet: get,
            actionOnRelease: release,
            actionOnDestroy: e => Destroy(e.gameObject),
            collectionCheck: Application.isEditor, // Safety check during development
            defaultCapacity: DEFAULT_CAPACITY, // 10
            maxSize: 25
        );

        await warmUpAsync();
    }

    private void get(ScorePopup scorePopup)
    {
        scorePopup.gameObject.SetActive(true);
    }

    private void release(ScorePopup scorePopup)
    {
        scorePopup.gameObject.SetActive(false);
    }

    private async UniTask warmUpAsync()
    {
        var items = new ScorePopup[DEFAULT_CAPACITY];

        for (int i = 0; i < DEFAULT_CAPACITY; i++)
        {
            items[i] = pool.Get();

            // Carries on in the next frame once this frame's loading budget is spent
            await FrameLoadBudgeter.YieldIfSpentAsync();
        }

        for (int i = 0; i < DEFAULT_CAPACITY; i++)
        {
            pool.Release(items[i]);
        }
    }
}
