using UnityEngine;

[CreateAssetMenu(menuName = "Survivor/Abilities/Auto Heal", fileName = "AutoHealAbility")]
public sealed class AutoHealAbilityData : SpecialAbilityData
{
    [SerializeField, Min(0.01f), Tooltip("每隔多少秒觸發一次恢復。")]
    private float intervalSeconds = 5f;

    [SerializeField, Range(0.1f, 100f), Tooltip("每次恢復最大生命值的百分比。")]
    private float healPercent = 5f;

    public override string Description =>
        $"每 {intervalSeconds:0.##} 秒恢復最大生命值的 {healPercent:0.##}%";

    public override bool IsValid =>
        intervalSeconds > 0f && healPercent > 0f && healPercent <= 100f;

    public override AbilityRuntime CreateRuntime()
    {
        if (!IsValid) return null;
        return new AutoHealAbilityRuntime(intervalSeconds, healPercent / 100f);
    }
}
