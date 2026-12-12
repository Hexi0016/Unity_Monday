using UnityEngine;

public sealed class FrenzyFireAbilityRuntime : AbilityRuntime
{
    private readonly float intervalSeconds;
    private readonly float projectileSpeedMultiplier;

    private AbilityContext context;
    private float elapsedSeconds;
    private bool empoweredAttackReady;

    public FrenzyFireAbilityRuntime(float intervalSeconds, float projectileSpeedMultiplier)
    {
        this.intervalSeconds = intervalSeconds;
        this.projectileSpeedMultiplier = projectileSpeedMultiplier;
    }

    public override void Activate(AbilityContext context)
    {
        if (context == null || intervalSeconds <= 0f || projectileSpeedMultiplier <= 1f)
            return;

        this.context = context;
        elapsedSeconds = 0f;
        empoweredAttackReady = false;

        this.context.Tick += HandleTick;
        this.context.ProjectileSpawned += HandleProjectileSpawned;
    }

    public override void Deactivate()
    {
        if (context != null)
        {
            context.Tick -= HandleTick;
            context.ProjectileSpawned -= HandleProjectileSpawned;
        }

        context = null;
        elapsedSeconds = 0f;
        empoweredAttackReady = false;
    }

    private void HandleTick(float deltaTime)
    {
        if (context == null || deltaTime <= 0f ||
            context.Player == null || context.Player.IsDead ||
            empoweredAttackReady)
            return;

        elapsedSeconds += deltaTime;

        if (elapsedSeconds >= intervalSeconds)
        {
            elapsedSeconds = intervalSeconds;
            empoweredAttackReady = true;
        }
    }

    private void HandleProjectileSpawned(Projectile projectile, float currentSpeedMultiplier)
    {
        if (!empoweredAttackReady || projectile == null ||
            context == null || context.Player == null || context.Player.IsDead)
            return;

        Rigidbody projectileRigidbody = projectile.GetComponent<Rigidbody>();
        if (projectileRigidbody == null || projectileRigidbody.isKinematic)
            return;

        projectileRigidbody.linearVelocity *= projectileSpeedMultiplier;

        empoweredAttackReady = false;
        elapsedSeconds = 0f;
    }
}
