using System.Numerics;
using Dalamud.Hooking;
using FFXIVClientStructs.FFXIV.Client.Game.Character;
using FFXIVClientStructs.FFXIV.Client.Game.Object;

namespace AntiHeadache;

/// <summary>Drops the action result on our client, so no animation, effect, sound or log line is created.</summary>
internal sealed unsafe class CastFilter : IDisposable
{
    private readonly Configuration config;
    private readonly PeopleList people;
    private readonly Hook<ActionEffectHandler.Delegates.Receive> hook;

    internal int Seen { get; private set; }
    internal int Hidden { get; private set; }
    internal DateTime LastMatch { get; private set; }

    internal CastFilter(Configuration config, PeopleList people)
    {
        this.config = config;
        this.people = people;
        hook = Services.Interop.HookFromAddress<ActionEffectHandler.Delegates.Receive>(
            ActionEffectHandler.Addresses.Receive.Value, Detour);
        hook.Enable();
    }

    private void Detour(uint casterId, Character* caster, Vector3* pos, ActionEffectHandler.Header* header,
        ActionEffectHandler.TargetEffects* effects, GameObjectId* targets)
    {
        try
        {
            // SourceSequence != 0 means our own cast; dropping it would break our animation lock.
            if (header->ActionId == Skill.Peloton.ActionId && header->ActionType == 1 && header->SourceSequence == 0)
            {
                Seen++;
                if (people.Contains(casterId))
                {
                    LastMatch = DateTime.UtcNow;
                    if (config.HideCast)
                    {
                        Hidden++;
                        return;
                    }
                }
            }
        }
        catch (Exception e)
        {
            Services.Log.Error(e, "Cast check failed");
        }

        hook.Original(casterId, caster, pos, header, effects, targets);
    }

    public void Dispose() => hook.Dispose();
}
