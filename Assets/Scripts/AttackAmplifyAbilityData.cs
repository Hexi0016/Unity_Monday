using UnityEngine;

[CreateAssetMenu(menuName = "Survivor/Abilities/Attack Amplify", fileName = "AttackAmplifyAbility")]
public sealed class AttackAmplifyAbilityData : SpecialAbilityData
{
    [SerializeField, Min(0.01f), Tooltip("每隔多少秒準備一次強化攻擊。")]
    private float intervalSeconds = 5f;

    [SerializeField, Min(1.01f), Tooltip("強化攻擊的總傷害倍率。2 代表造成原本的兩倍傷害。")]
    private float damageMultiplier = 2f;

    public override string Description =>
        $"每 {intervalSeconds:0.##} 秒，下一次攻擊造成 {damageMultiplier:0.##} 倍傷害";

    public override bool IsValid =>
        intervalSeconds > 0f && damageMultiplier > 1f;

    public override AbilityRuntime CreateRuntime()
    {
        if (!IsValid) return null;
        return new AttackAmplifyAbilityRuntime(intervalSeconds, damageMultiplier);
    }
}
