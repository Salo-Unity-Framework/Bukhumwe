using Cysharp.Threading.Tasks;
using Salo.Infrastructure;
using UnityEngine;

/// <summary>
/// Part of the TitleSceneManager prefab, this dictates the app flow.
/// Basically this loads the gameplay scene.
/// </summary>
public class TitleFlowManager : MonoBehaviour
{
    private void OnEnable()
    {
        SceneLoadEvents.OnSceneReady += handleSceneReady;
        RunEvents.OnEnemyHit += handleEnemyHit;
    }

    private void OnDisable()
    {
        SceneLoadEvents.OnSceneReady -= handleSceneReady;
        RunEvents.OnEnemyHit -= handleEnemyHit;
    }

    private void handleSceneReady()
    {
        BukhumweController.Instance.ShowTitle();
    }

    // The title scene has a single enemy that can be hit to start gameplay
    private void handleEnemyHit(Enemy _) => startGameAsync().Forget();

    private async UniTaskVoid startGameAsync()
    {
        // Taken before the first await: reading it once this is destroyed throws
        var cancellationToken = destroyCancellationToken;

        var appFlowConfig = AppSOHolder.Instance.AppFlowConfig;

        // Animate the title
        await BukhumweController.Instance.PlayGameStartAsync();

        // Load the gameplayScene a little after the start effects completes
        await UniTask.Delay(250, cancellationToken: cancellationToken);
        SceneLoadEvents.MajorSceneLoadRequested(appFlowConfig.GameplayScene);
    }
}
