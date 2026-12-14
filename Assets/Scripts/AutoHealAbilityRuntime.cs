using UnityEngine;

public sealed class AutoHealAbilityRuntime : AbilityRuntime
{
    private readonly float intervalSeconds;
    private readonly float healFraction;
    private AbilityContext context;
    private float elapsedSeconds;

    public AutoHealAbilityRuntime(float intervalSeconds, float healFraction)
    {
        this.intervalSeconds = intervalSeconds;
        this.healFraction = healFraction;
    }

    public override void Activate(AbilityContext context)
    {
        if (context == null || intervalSeconds <= 0f || healFraction <= 0f)
            return;

        this.context = context;
        elapsedSeconds = 0f;
        this.context.Tick += HandleTick;
    }

    public override void Deactivate()
    {
        if (context != null)
            context.Tick -= HandleTick;

        context = null;
        elapsedSeconds = 0f;
    }

    private void HandleTick(float deltaTime)
    {
        if (context == null || deltaTime <= 0f || context.Player == null ||
            context.Player.IsDead)
            return;

        elapsedSeconds += deltaTime;

        while (elapsedSeconds >= intervalSeconds)
        {
            elapsedSeconds -= intervalSeconds;

            PlayerUnit player = context.Player;
            if (player.IsDead) return;

            player.Heal(player.MaxHealth * healFraction);
        }
    }
}
