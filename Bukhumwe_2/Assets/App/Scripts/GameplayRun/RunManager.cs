using Cysharp.Threading.Tasks;
using Salo.Infrastructure;
using UnityEngine;
using UnityEngine.Assertions;

/// <summary>
/// Part of the GameplayRun prefab, this controls the run flow
/// </summary>
public class RunManager : MonoBehaviour
{
    [SerializeField] private RunConfigSO runConfig;
    [SerializeField] private RunRuntimeDataSO runRuntimeData;

    private void OnEnable()
    {
        SceneLoadEvents.OnSceneReady += handleSceneReady;
        SceneLoadEvents.OnMajorSceneChanging += handleMajorSceneChanging;
        RunEvents.OnHealthUpdated += handleHealthUpdated;
    }

    private void OnDisable()
    {
        SceneLoadEvents.OnSceneReady -= handleSceneReady;
        SceneLoadEvents.OnMajorSceneChanging -= handleMajorSceneChanging;
        RunEvents.OnHealthUpdated -= handleHealthUpdated;
    }

    private void Start()
    {
        // Set viewport extents
        var mainCamera = Camera.main;
        Assert.IsNotNull(mainCamera);

        var y = mainCamera.orthographicSize;
        var x = (y * Screen.width) / Screen.height;
        runRuntimeData.ViewportExtent = new Vector2(x, y);
    }

    private void handleSceneReady() => startRunAsync().Forget();

    // RuntimeData outlives the scene, so reset the run state before the
    // scene unloads, while its objects can still react to the change
    private void handleMajorSceneChanging() => setRunState(RunState.None);

    private async UniTaskVoid startRunAsync()
    {
        setRunState(RunState.Intro);

        // Wait before starting gameplay
        await UniTask.Delay(runConfig.RunIntroMilliseconds, cancellationToken: destroyCancellationToken);

        runRuntimeData.StartTime = Time.time;
        setRunState(RunState.Play);
    }

    private void handleHealthUpdated(int _, int updatedHealth)
    {
        // Trigger player death on 0 health. Only from Play, since two enemies
        // reaching the base in the same physics step would trigger it twice
        if (updatedHealth <= 0 && runRuntimeData.CurrentRunState == RunState.Play)
        {
            processPlayerDeathAsync().Forget();
        }
    }

    private async UniTaskVoid processPlayerDeathAsync()
    {
        // Taken before the first await: reading it once RunManager is destroyed throws
        var cancellationToken = destroyCancellationToken;

        setRunState(RunState.Outro);
        RunEvents.PlayerDeath();

        await PlayerDeathHandler.Instance.HandlePlayerDeathAsync();

        // Load title scene after a small delay
        await UniTask.Delay(500, cancellationToken: cancellationToken);
        SceneLoadEvents.TitleSceneLoadRequested();
    }

    private void setRunState(RunState newState)
    {
        // Ignore if already in the state
        if (newState == runRuntimeData.CurrentRunState) return;

        var oldState = runRuntimeData.CurrentRunState;

        runRuntimeData.CurrentRunState = newState;
        RunEvents.RunStateChanged(oldState, newState);
    }
}
