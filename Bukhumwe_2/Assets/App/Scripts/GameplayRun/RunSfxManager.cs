using UnityEngine;

/// <summary>
/// Part of the GameplayRun prefab, this listens
/// to run events and handles SFX
/// </summary>
public class RunSfxManager : MonoBehaviour
{
    [SerializeField] private RunConfigSO runConfig;

    private void OnEnable()
    {
        RunEvents.OnEnemyHit += handleEnemyHit;
        RunEvents.OnHealthUpdated += handleHealthUpdated;
    }

    private void OnDisable()
    {
        RunEvents.OnEnemyHit -= handleEnemyHit;
        RunEvents.OnHealthUpdated -= handleHealthUpdated;
    }

    private void handleEnemyHit(Enemy enemy)
    {
        SfxPlayer.Instance.PlayOneShot(runConfig.EnemyHitClip);
    }

    private void handleHealthUpdated(int healthDelta, int _)
    {
        // Only a hit lowers health. Setting the starting health
        // raises this too, with a positive delta
        if (healthDelta >= 0) return;

        SfxPlayer.Instance.PlayOneShot(runConfig.PlayerHitClip); // Play SFX
    }
}
