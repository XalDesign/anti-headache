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
    private readonly ushort[] ids = Skill.Peloton.StatusIds;
    private readonly Func<uint, bool> isHiddenSource;
    private readonly Hook<ProcessStatusesDelegate> processHook;
    private readonly Hook<HudStatus.Delegates.Update> updateHook;
    private readonly Hook<HudStatus.Delegates.UpdateCharacter> updateCharacterHook;

    /// <summary>Whether a buff was ever hidden. Tells "not recognized" from "drawn elsewhere" in a bug report.</summary>
    internal bool Matched { get; private set; }

    internal BuffFilter(Configuration config, PeopleList people)
    {
        this.config = config;
        isHiddenSource = people.Contains;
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

    /// <summary>The game calls the hooks every frame, so this has to be cheap when there is nothing to hide.</summary>
    private bool Hide(StatusManager* statuses, Span<ushort> saved)
    {
        if (!config.HideBuffIcon || config.People.Count == 0 || statuses == null) return false;
        try
        {
            if (StatusMask.Hide(statuses->Status, saved, ids, isHiddenSource) == 0) return false;
            return Matched = true;
        }
        catch (Exception e)
        {
            StatusMask.Restore(statuses->Status, saved);
            Services.Log.Error(e, "Buff check failed");
            return false;
        }
    }

    private uint ProcessDetour(HudStatus.Status* self, nint maxIndex, nint entityId1, nint entityId2,
        StatusManager* statuses, nint playerState, nint unk1, nint unk2, nint unk3, nint unk4, nint unk5)
    {
        Span<ushort> saved = stackalloc ushort[60];
        var hidden = Hide(statuses, saved);
        try { return processHook.Original(self, maxIndex, entityId1, entityId2, statuses, playerState, unk1, unk2, unk3, unk4, unk5); }
        finally { if (hidden) StatusMask.Restore(statuses->Status, saved); }
    }

    private void UpdateDetour(HudStatus* self, NumberArrayData* numbers, StringArrayData* strings)
    {
        Span<ushort> saved = stackalloc ushort[60];
        var own = OwnStatuses();
        var hidden = Hide(own, saved);
        try { updateHook.Original(self, numbers, strings); }
        finally { if (hidden) StatusMask.Restore(own->Status, saved); }
    }

    private void UpdateCharacterDetour(HudStatus* self, NumberArrayData* numbers)
    {
        Span<ushort> saved = stackalloc ushort[60];
        var own = OwnStatuses();
        var hidden = Hide(own, saved);
        try { updateCharacterHook.Original(self, numbers); }
        finally { if (hidden) StatusMask.Restore(own->Status, saved); }
    }

    public void Dispose()
    {
        processHook.Dispose();
        updateHook.Dispose();
        updateCharacterHook.Dispose();
    }
}
