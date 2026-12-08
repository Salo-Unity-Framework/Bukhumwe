using Cysharp.Threading.Tasks;
using DG.Tweening;
using System.Text;
using System.Threading;
using TMPro;
using UnityEngine;

/// <summary>
/// Script on the ScorePopup prefab
/// </summary>
public class ScorePopup : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreTextUI;

    private static StringBuilder stringBuilder = new StringBuilder();

    private const float Y_AMOUNT = 1f; // Amount to move up
    private const float DURATION_SECONDS = 1f;

    // The offset from the enemy position to spawn the popup
    private static readonly Vector3 SPAWN_OFFSET = new Vector3(0, 0.25f, 0);

    // Going back to the pool disables a popup without destroying it,
    // so its waits take this instead of destroyCancellationToken.
    // We want to cancel on OnDisable instead of OnDestroy.
    private CancellationTokenSource disableSource;

    private void OnEnable() => disableSource = new CancellationTokenSource();

    private void OnDisable()
    {
        disableSource.Cancel();
        disableSource.Dispose();
    }

    /// <summary>
    /// Show the score and then wait to be released
    /// </summary>
    public async UniTask ShowAsync(int score, Vector3 enemyPosition)
    {
        stringBuilder.Clear();
        stringBuilder.Append('+');
        stringBuilder.Append(score);
        scoreTextUI.text = stringBuilder.ToString();

        transform.position = enemyPosition + SPAWN_OFFSET;

        // Animate. Going back to the pool doesn't destroy the popup, so
        // the tweens that aren't awaited are killed when it's disabled
        _ = scoreTextUI.DOFade(0, DURATION_SECONDS).From(1f)
            .SetLink(gameObject, LinkBehaviour.KillOnDisable);
        _ = transform.DOLocalMoveY(transform.position.y + Y_AMOUNT, DURATION_SECONDS)
            .SetLink(gameObject, LinkBehaviour.KillOnDisable);
        // KillAndCancelAwait, since a plain Kill would let the await finish normally
        await scoreTextUI.transform.DOScale(1.2f, DURATION_SECONDS)
            .From(1f) .SetEase(Ease.InCubic)
            .ToUniTask(TweenCancelBehaviour.KillAndCancelAwait, disableSource.Token);
    }

    [NaughtyAttributes.Button]
    private void debugShow() => ShowAsync(18, Vector3.zero).Forget();
}
