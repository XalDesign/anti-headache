using Dalamud.Bindings.ImGui;
using Dalamud.Game.ClientState.Objects.SubKinds;
using Dalamud.Interface.Windowing;

namespace AntiHeadache;

internal sealed class ConfigWindow(Plugin plugin) : Window("Anti Headache", ImGuiWindowFlags.AlwaysAutoResize)
{
    public override void Draw()
    {
        var config = plugin.Config;

        ImGui.TextUnformatted("Hide Peloton cast by:");
        Person? remove = null;
        foreach (var person in config.People)
        {
            if (ImGui.SmallButton($"Remove##{person.Name}{person.WorldId}")) remove = person;
            ImGui.SameLine();
            ImGui.TextUnformatted($"{person.Name} @ {person.WorldName}");
        }
        if (remove != null && config.People.Remove(remove)) SavePeople();

        var target = Services.Targets.Target as IPlayerCharacter;
        if (target?.EntityId == Services.Objects.LocalPlayer?.EntityId) target = null;
        ImGui.BeginDisabled(target == null);
        if (ImGui.Button(target == null ? "Target a player first" : $"Add {target.Name.TextValue}###add") && target != null)
        {
            var person = new Person(target.Name.TextValue, target.HomeWorld.RowId, target.HomeWorld.Value.Name.ExtractText());
            if (!config.People.Contains(person))
            {
                config.People.Add(person);
                SavePeople();
            }
        }
        ImGui.EndDisabled();

        ImGui.Separator();
        ImGui.TextUnformatted("What to hide:");
        var cast = config.HideCast;
        if (ImGui.Checkbox("Animation, effect and sound", ref cast)) { config.HideCast = cast; config.Save(); }
        var buff = config.HideBuffIcon;
        if (ImGui.Checkbox("Buff icon (your status bar and party list)", ref buff)) { config.HideBuffIcon = buff; config.Save(); }
        var text = config.HideText;
        if (ImGui.Checkbox("Flying text and battle log", ref text)) { config.HideText = text; config.Save(); }

        ImGui.Separator();
        ImGui.TextUnformatted($"Pelotons hidden: {plugin.Casts.Hidden}");
        if (plugin.Buffs == null) ImGui.TextUnformatted("Buff icons can't be hidden. The plugin probably needs an update.");
        if (ImGui.Button("Copy diagnostics")) ImGui.SetClipboardText(Diagnostics());
    }

    private void SavePeople()
    {
        plugin.People.Forget();
        plugin.Config.Save();
    }

    private string Diagnostics()
    {
        var (config, casts, buffs) = (plugin.Config, plugin.Casts, plugin.Buffs);
        return string.Join('\n',
            $"Anti Headache {typeof(Plugin).Assembly.GetName().Version}, people on list: {config.People.Count}",
            $"Options: cast {config.HideCast}, buff {config.HideBuffIcon}, text {config.HideText}",
            $"Casts: {casts.Calls} actions, {casts.Seen} Pelotons, {casts.Hidden} hidden",
            $"Last caster: {plugin.People.Explain(casts.LastCaster)}, sequence {casts.LastSequence}",
            buffs == null
                ? "Buffs: unavailable (see /xllog)"
                : $"Buff updates: lists {buffs.ListCalls}, own bar {buffs.OwnBarCalls}, character {buffs.CharacterCalls}; "
                    + $"hidden: lists {buffs.ListHits}, own bar {buffs.OwnBarHits}",
            $"Last buff source: {plugin.People.Explain(buffs?.LastSource ?? 0)}",
            $"Texts hidden: {plugin.Texts.Hidden}");
    }
}
