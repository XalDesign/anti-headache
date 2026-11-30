namespace AntiHeadache;

/// <summary>Everything that identifies one hidden skill in the game data.</summary>
internal sealed record Skill(uint ActionId, ushort[] StatusIds, uint StatusIconId, TimeSpan Duration)
{
    internal static readonly Skill Peloton = new(7557, [1199, 1985], 213908, TimeSpan.FromSeconds(30));
}
