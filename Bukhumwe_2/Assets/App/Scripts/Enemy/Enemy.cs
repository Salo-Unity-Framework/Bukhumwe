using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine;

/// <summary>
/// The base class for all enemies and is on the EnemyBase prefab (and its variants).
/// </summary>
public class Enemy : MonoBehaviour
{
    [Header("References")]

    // Use Rigidbody for proper collisions and triggers
    [SerializeField] private Rigidbody2D rigidbody;

    [SerializeField] private Collider2D hitCollider;
    public Collider2D HitCollider => hitCollider;

    [SerializeField] private Transform visuals;
    [SerializeField] private GameObject aliveVisuals;
    [SerializeField] private GameObject deathVisuals;
    [SerializeField] private Animator deathAnimator;

    // Set by Launch
    private float speed;
    public float Speed => speed;

    private Vector3 normalizedDirection;

    // Going back to the pool disables an enemy without destroying it,
    // so its waits take this instead of destroyCancellationToken.
    // We want to cancel on OnDisable instead of OnDestroy.
    private CancellationTokenSource disableSource;

    private void OnEnable() => disableSource = new CancellationTokenSource();

    private void OnDisable()
    {
        disableSource.Cancel();
        disableSource.Dispose();
    }

    private void FixedUpdate()
    {
        move();
    }

    /// <summary>
    /// Sets up an enemy taken from the pool, then activates it so
    /// that nothing on it starts from where it was last used.
    /// </summary>
    public void Launch(Vector3 position, float speed, Vector3 normalizedDirection)
    {
        transform.position = position;
        this.speed = speed;
        this.normalizedDirection = normalizedDirection;

        // Rotate visuals so flames face along the direction of travel
        visuals.up = -normalizedDirection;
        toggleVisualsAndCollider(isAlive: true);

        gameObject.SetActive(true);
    }

    private void move()
    {
        // Move in Play state only
        if (AppSOHolder.Instance.RunRuntimeData.CurrentRunState != RunState.Play) return;

        var newPosition = transform.position + Time.deltaTime * speed * normalizedDirection;
        rigidbody.MovePosition(newPosition);
    }

    // The enemy was hit
    public virtual void ProcessHit()
    {
        RunEvents.EnemyHit(this);
        destroyAsync().Forget();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Ignore if this didn't collide with the Player base
        if (collision.gameObject.layer != AppSOHolder.Instance.RunConfig.PlayerLayer) return;

        // The enemy has hit the player base. PlayerBase
        // will process its own trigger event.

        destroyAsync().Forget();
    }

    private void toggleVisualsAndCollider(bool isAlive)
    {
        hitCollider.enabled = isAlive;
        aliveVisuals.SetActive(isAlive);
        deathVisuals.SetActive(!isAlive);
    }

    private async UniTaskVoid destroyAsync()
    {
        toggleVisualsAndCollider(isAlive: false); // will enable and start explosion animation

        // Activating deathVisuals restarts the explosion, even when reused.
        // Its one state doesn't loop, so it has ended at normalizedTime 1
        await UniTask.WaitUntil(deathAnimator,
            static animator => animator.GetCurrentAnimatorStateInfo(0).normalizedTime >= 1f,
            cancellationToken: disableSource.Token);

        deathVisuals.SetActive(false);

        // Avoiding releasing to pool here since the enemy may be spawned without
        // a pooler. Let the spawner that used pooling handle the release.
        RunEvents.EnemyReleaseReady(this);
    }
}
