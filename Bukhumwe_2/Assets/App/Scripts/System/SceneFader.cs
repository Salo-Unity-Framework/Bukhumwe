using Cysharp.Threading.Tasks;
using Salo.Infrastructure;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

// This bootstrapped system (on SceneFader prefab)
// handles scene fade throughout the game
public class SceneFader : SceneFaderBase
{
    // Caps each frame's step, so the long frame after a scene
    // activates doesn't skip most of the fade in one go
    private const float MAX_STEP_SECONDS = 0.05f;

    [Header("References")]
    [SerializeField] private Canvas canvasUI;
    [FormerlySerializedAs("faderImage")]
    [SerializeField] private Image faderImageUI;

    // Lets a newer fade take over from one that's still running
    private int currentFadeId;

    private void Awake()
    {
        // Start covered, so startup shows a clean screen. The first OnSceneReady uncovers it
        canvasUI.enabled = true;
        setAlpha(1f);
    }

    protected override void OnEnable()
    {
        base.OnEnable(); // registers this as the scene fader
        SceneLoadEvents.OnSceneReady += handleSceneReady;
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        SceneLoadEvents.OnSceneReady -= handleSceneReady;
    }

    public override UniTask FadeOutAsync()
        => fadeToAsync(1f, AppSOHolder.Instance.AppFlowConfig.SceneFadeOutSeconds);

    private void handleSceneReady()
        => fadeToAsync(0f, AppSOHolder.Instance.AppFlowConfig.SceneFadeInSeconds).Forget();

    private async UniTask fadeToAsync(float targetAlpha, float durationSeconds)
    {
        int fadeId = ++currentFadeId;

        canvasUI.enabled = true;

        // Moves at a constant speed from the current alpha, so fading to the alpha
        // it already has ends at once. Unscaled time keeps it going while paused
        while (!Mathf.Approximately(faderImageUI.color.a, targetAlpha))
        {
            await UniTask.Yield(PlayerLoopTiming.Update, destroyCancellationToken);
            if (fadeId != currentFadeId) return; // a newer fade took over

            var stepSeconds = Mathf.Min(Time.unscaledDeltaTime, MAX_STEP_SECONDS);
            var step = durationSeconds > 0f ? stepSeconds / durationSeconds : 1f;
            setAlpha(Mathf.MoveTowards(faderImageUI.color.a, targetAlpha, step));
        }

        setAlpha(targetAlpha);

        // Off once clear, so it costs nothing
        canvasUI.enabled = targetAlpha > 0f;
    }

    private void setAlpha(float alpha)
    {
        var color = faderImageUI.color;
        color.a = alpha;
        faderImageUI.color = color;
    }
}
