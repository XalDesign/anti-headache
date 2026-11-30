using FFXIVClientStructs.FFXIV.Client.Game;

namespace AntiHeadache;

/// <summary>
/// Blanks matching buffs while the game builds its UI and puts them back right after.
/// The buff itself must survive: the client uses it for movement speed.
/// </summary>
public static class StatusMask
{
    /// <param name="saved">Receives the blanked id per slot (0 = untouched). Must be as long as <paramref name="slots"/>.</param>
    /// <returns>Number of blanked slots.</returns>
    public static int Hide(Span<Status> slots, Span<ushort> saved, ReadOnlySpan<ushort> ids, Func<uint, bool> isHiddenSource)
    {
        saved.Clear();
        var hidden = 0;
        for (var i = 0; i < slots.Length; i++)
        {
            if (!ids.Contains(slots[i].StatusId) || !isHiddenSource(slots[i].SourceObject.ObjectId)) continue;
            saved[i] = slots[i].StatusId;
            slots[i].StatusId = 0;
            hidden++;
        }
        return hidden;
    }

    /// <summary>Restores blanked slots, unless the game has written a new status there meanwhile.</summary>
    public static void Restore(Span<Status> slots, ReadOnlySpan<ushort> saved)
    {
        for (var i = 0; i < slots.Length; i++)
            if (saved[i] != 0 && slots[i].StatusId == 0)
                slots[i].StatusId = saved[i];
    }
}
