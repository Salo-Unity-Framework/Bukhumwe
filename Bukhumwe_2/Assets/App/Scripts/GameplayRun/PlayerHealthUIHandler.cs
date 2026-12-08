using DG.Tweening;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

/// <summary>
/// Part of the GameplayUI prefab, this updates the player health bar
/// </summary>
public class PlayerHealthUIHandler : MonoBehaviour
{
    [FormerlySerializedAs("healthBarImage")]
    [SerializeField] private Image healthBarImageUI;

    private void OnEnable()
    {
        RunEvents.OnRunStateChanged += handleRunStateChanged;
        RunEvents.OnHealthUpdated += handleHealthUpdated;
    }

    private void OnDisable()
    {
        RunEvents.OnRunStateChanged -= handleRunStateChanged;
        RunEvents.OnHealthUpdated -= handleHealthUpdated;
    }

    private void handleRunStateChanged(RunState _, RunState newState)
    {
        switch (newState)
        {
            case RunState.Intro:
                healthBarImageUI.DOFade(1, 1f).From(0).SetDelay(1f).SetLink(gameObject);
                break;
        }
    }

    private void handleHealthUpdated(int _, int updatedHealth)
    {
        var fillPercentage = (float)updatedHealth / AppSOHolder.Instance.RunConfig.StartintPlayerHealth;
        fillPercentage = Mathf.Clamp01(fillPercentage); // Don't go beyond [0,1]

        healthBarImageUI.fillAmount = fillPercentage;
    }
}
