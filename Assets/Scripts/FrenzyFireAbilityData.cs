using UnityEngine;

[CreateAssetMenu(menuName = "Survivor/Abilities/Frenzy Fire", fileName = "FrenzyFireAbility")]
public sealed class FrenzyFireAbilityData : SpecialAbilityData
{
    [SerializeField, Min(0.01f), Tooltip("每隔多少秒準備一次加速攻擊。")]
    private float intervalSeconds = 5f;

    [SerializeField, Min(1.01f), Tooltip("強化攻擊的子彈速度倍率。2 代表速度變成原本的兩倍。")]
    private float projectileSpeedMultiplier = 2f;

    public override string Description =>
        $"每 {intervalSeconds:0.##} 秒，下一次攻擊的子彈速度提升至 {projectileSpeedMultiplier:0.##} 倍";

    public override bool IsValid =>
        intervalSeconds > 0f && projectileSpeedMultiplier > 1f;

    public override AbilityRuntime CreateRuntime()
    {
        if (!IsValid) return null;
        return new FrenzyFireAbilityRuntime(intervalSeconds, projectileSpeedMultiplier);
    }
}
