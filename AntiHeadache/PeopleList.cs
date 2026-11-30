using Dalamud.Game.ClientState.Objects.SubKinds;

namespace AntiHeadache;

/// <summary>Answers whether an entity is one of the people on the list.</summary>
internal sealed class PeopleList(Configuration config)
{
    internal bool Contains(uint entityId)
    {
        if (config.People.Count == 0) return false;

        // Party first: members stay listed even when they are out of render range.
        foreach (var member in Services.Party)
            if (member.EntityId == entityId)
                return Contains(member.Name.TextValue, member.World.RowId);

        return Services.Objects.SearchByEntityId(entityId) is IPlayerCharacter player
            && Contains(player.Name.TextValue, player.HomeWorld.RowId);
    }

    private bool Contains(string name, uint worldId) =>
        config.People.Exists(p => p.WorldId == worldId && p.Name.Equals(name, StringComparison.OrdinalIgnoreCase));
}
