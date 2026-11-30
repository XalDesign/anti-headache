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
        if (remove != null && config.People.Remove(remove)) config.Save();

        var target = Services.Targets.Target as IPlayerCharacter;
        if (target?.EntityId == Services.Objects.LocalPlayer?.EntityId) target = null;
        ImGui.BeginDisabled(target == null);
        if (ImGui.Button(target == null ? "Target a player first" : $"Add {target.Name.TextValue}###add") && target != null)
        {
            var person = new Person(target.Name.TextValue, target.HomeWorld.RowId, target.HomeWorld.Value.Name.ExtractText());
            if (!config.People.Contains(person))
            {
                config.People.Add(person);
                config.Save();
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
        ImGui.TextUnformatted($"Pelotons seen: {plugin.Casts.Seen}, hidden: {plugin.Casts.Hidden}");
        ImGui.TextUnformatted(plugin.Buffs == null
            ? "Buff display: unavailable (see /xllog)"
            : $"Buff display: lists {plugin.Buffs.ListHits}, your status bar {plugin.Buffs.OwnBarHits}");
        ImGui.TextUnformatted($"Texts hidden: {plugin.Texts.Hidden}");
    }
}
