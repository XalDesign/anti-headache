using Dalamud.Game.ClientState.Objects.SubKinds;

namespace AntiHeadache;

/// <summary>Answers whether an entity is one of the people on the list.</summary>
internal sealed class PeopleList(Configuration config)
{
    /// <summary>Last time a hidden skill of someone on the list was seen, as a cast or as a running buff.</summary>
    internal DateTime LastMatch { get; private set; }

    // The HUD asks several times per frame, and reading names from the game is the expensive part.
    private readonly Dictionary<uint, bool> cache = [];
    private long cachedAt;

    internal bool Contains(uint entityId)
    {
        if (config.People.Count == 0) return false;
        if (Environment.TickCount64 - cachedAt > 1000) Forget();
        if (!cache.TryGetValue(entityId, out var listed))
            cache[entityId] = listed = Find(entityId) is var (name, worldId)
                && IsListed(name, worldId);
        if (listed) LastMatch = DateTime.UtcNow;
        return listed;
    }

    internal bool IsListed(string name, uint worldId) =>
        config.People.Exists(p => SameName(p, name) && p.WorldId == worldId);

    /// <summary>Drops cached answers, so that changes to the list apply at once.</summary>
    internal void Forget()
    {
        cache.Clear();
        cachedAt = Environment.TickCount64;
    }

    private static (string Name, uint WorldId)? Find(uint entityId)
    {
        // Party first: members stay listed even when they are out of render range.
        foreach (var member in Services.Party)
            if (member.EntityId == entityId)
                return (member.Name.TextValue, member.World.RowId);

        return Services.Objects.SearchByEntityId(entityId) is IPlayerCharacter player
            ? (player.Name.TextValue, player.HomeWorld.RowId)
            : null;
    }

    private static bool SameName(Person person, string name) =>
        person.Name.Equals(name, StringComparison.OrdinalIgnoreCase);
}
