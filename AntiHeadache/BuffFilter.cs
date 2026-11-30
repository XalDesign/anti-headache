using Dalamud.Hooking;
using FFXIVClientStructs.FFXIV.Client.Game;
using FFXIVClientStructs.FFXIV.Client.Game.Control;
using FFXIVClientStructs.FFXIV.Client.UI.Agent;
using FFXIVClientStructs.FFXIV.Component.GUI;

namespace AntiHeadache;

/// <summary>Hides the buff wherever the game builds its own buff list and the party list.</summary>
internal sealed unsafe class BuffFilter : IDisposable
{
    // Integer arguments as nint: passes every register/stack slot through unchanged.
    private delegate uint ProcessStatusesDelegate(HudStatus.Status* self, nint maxIndex, nint entityId1, nint entityId2,
        StatusManager* statuses, nint playerState, nint unk1, nint unk2, nint unk3, nint unk4, nint unk5);

    private readonly Configuration config;
    private readonly PeopleList people;
    private readonly Hook<ProcessStatusesDelegate> processHook;
    private readonly Hook<HudStatus.Delegates.Update> updateHook;
    private readonly Hook<HudStatus.Delegates.UpdateCharacter> updateCharacterHook;

    internal long ListCalls { get; private set; }
    internal long OwnBarCalls { get; private set; }
    internal long CharacterCalls { get; private set; }
    internal uint LastSource { get; private set; }
    internal long ListHits { get; private set; }
    internal long OwnBarHits { get; private set; }

    internal BuffFilter(Configuration config, PeopleList people)
    {
        this.config = config;
        this.people = people;
        processHook = Services.Interop.HookFromAddress<ProcessStatusesDelegate>(
            HudStatus.Status.Addresses.ProcessStatuses.Value, ProcessDetour);
        updateHook = Services.Interop.HookFromAddress<HudStatus.Delegates.Update>(
            HudStatus.Addresses.Update.Value, UpdateDetour);
        updateCharacterHook = Services.Interop.HookFromAddress<HudStatus.Delegates.UpdateCharacter>(
            HudStatus.Addresses.UpdateCharacter.Value, UpdateCharacterDetour);
        processHook.Enable();
        updateHook.Enable();
        updateCharacterHook.Enable();
    }

    private static StatusManager* OwnStatuses()
    {
        var player = Control.GetLocalPlayer();
        return player == null ? null : player->GetStatusManager();
    }

    private int Hide(StatusManager* statuses, Span<ushort> saved)
    {
        saved.Clear();
        if (!config.HideBuffIcon || statuses == null) return 0;
        try
        {
            return StatusMask.Hide(statuses->Status, saved, Skill.Peloton.StatusIds, IsHiddenSource);
        }
        catch (Exception e)
        {
            Services.Log.Error(e, "Buff check failed");
            return 0;
        }
    }

    private bool IsHiddenSource(uint entityId)
    {
        LastSource = entityId;
        return people.Contains(entityId);
    }

    private static void Restore(StatusManager* statuses, ReadOnlySpan<ushort> saved)
    {
        if (statuses != null) StatusMask.Restore(statuses->Status, saved);
    }

    private uint ProcessDetour(HudStatus.Status* self, nint maxIndex, nint entityId1, nint entityId2,
        StatusManager* statuses, nint playerState, nint unk1, nint unk2, nint unk3, nint unk4, nint unk5)
    {
        Span<ushort> saved = stackalloc ushort[60];
        ListCalls++;
        if (Hide(statuses, saved) > 0) ListHits++;
        try { return processHook.Original(self, maxIndex, entityId1, entityId2, statuses, playerState, unk1, unk2, unk3, unk4, unk5); }
        finally { Restore(statuses, saved); }
    }

    private void UpdateDetour(HudStatus* self, NumberArrayData* numbers, StringArrayData* strings)
    {
        Span<ushort> saved = stackalloc ushort[60];
        var own = OwnStatuses();
        if (Hide(own, saved) > 0) OwnBarHits++;
        OwnBarCalls++;
        try { updateHook.Original(self, numbers, strings); }
        finally { Restore(own, saved); }
    }

    private void UpdateCharacterDetour(HudStatus* self, NumberArrayData* numbers)
    {
        Span<ushort> saved = stackalloc ushort[60];
        var own = OwnStatuses();
        if (Hide(own, saved) > 0) OwnBarHits++;
        CharacterCalls++;
        try { updateCharacterHook.Original(self, numbers); }
        finally { Restore(own, saved); }
    }

    public void Dispose()
    {
        processHook.Dispose();
        updateHook.Dispose();
        updateCharacterHook.Dispose();
    }
}
