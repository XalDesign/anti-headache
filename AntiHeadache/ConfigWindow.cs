using System.Numerics;
using Dalamud.Bindings.ImGui;
using Dalamud.Game.ClientState.Objects.SubKinds;
using Dalamud.Interface.Utility;
using Dalamud.Interface.Windowing;

namespace AntiHeadache;

internal sealed class ConfigWindow(Plugin plugin) : Window("Anti Headache", ImGuiWindowFlags.AlwaysAutoResize)
{
    public override void Draw()
    {
        var config = plugin.Config;

        ImGui.TextUnformatted("Hide Peloton cast by:");
        DrawPeople();

        var target = Services.Targets.Target as IPlayerCharacter;
        if (target?.EntityId == Services.Objects.LocalPlayer?.EntityId) target = null;
        var person = target == null ? null
            : new Person(target.Name.TextValue, target.HomeWorld.RowId, target.HomeWorld.Value.Name.ExtractText());
        var listed = person != null && plugin.People.IsListed(person.Name, person.WorldId);
        var label = person == null ? "Target a player first"
            : listed ? $"{person.Name} @ {person.WorldName} is already on the list"
            : $"Add {person.Name} @ {person.WorldName}";
        ImGui.BeginDisabled(person == null || listed);
        if (ImGui.Button($"{label}###add") && person != null && !listed)
        {
            config.People.Add(person);
            SavePeople();
        }
        ImGui.EndDisabled();

        ImGui.Separator();
        ImGui.TextUnformatted("What to hide:");
        var cast = config.HideCast;
        if (ImGui.Checkbox("Animation, effect and sound", ref cast)) { config.HideCast = cast; config.Save(); }
        Hint("Skips the cast on your screen. Other players still see it.");
        var buff = config.HideBuffIcon;
        if (ImGui.Checkbox("Buff icon (your status bar and party list)", ref buff)) { config.HideBuffIcon = buff; config.Save(); }
        Hint("Only hides the icon. The buff still works.");
        var text = config.HideText;
        if (ImGui.Checkbox("Flying text and battle log", ref text)) { config.HideText = text; config.Save(); }
        Hint("Can also hide Peloton texts from other players for up to 35 seconds.");

        ImGui.Separator();
        ImGui.TextUnformatted($"Pelotons hidden: {plugin.Casts.Hidden}");
        if (plugin.Buffs == null) ImGui.TextUnformatted("Buff icons can't be hidden. The plugin probably needs an update.");
        if (ImGui.Button("Copy diagnostics")) ImGui.SetClipboardText(Diagnostics());
    }

    private static void Hint(string text)
    {
        if (ImGui.IsItemHovered()) ImGui.SetTooltip(text);
    }

    private void DrawPeople()
    {
        var config = plugin.Config;
        var flags = ImGuiTableFlags.Borders | ImGuiTableFlags.RowBg;
        // Fixed width, because stretch columns have nothing to stretch to in an auto-sized window.
        if (!ImGui.BeginTable("people", 3, flags, new Vector2(400 * ImGuiHelpers.GlobalScale, 0))) return;

        ImGui.TableSetupColumn("Player", ImGuiTableColumnFlags.WidthStretch);
        ImGui.TableSetupColumn("World", ImGuiTableColumnFlags.WidthFixed);
        ImGui.TableSetupColumn("##remove", ImGuiTableColumnFlags.WidthFixed);
        ImGui.TableHeadersRow();

        Person? remove = null;
        foreach (var entry in config.People)
        {
            ImGui.TableNextRow();
            ImGui.TableNextColumn();
            ImGui.TextUnformatted(entry.Name);
            ImGui.TableNextColumn();
            ImGui.TextUnformatted(entry.WorldName);
            ImGui.TableNextColumn();
            if (ImGui.SmallButton($"Remove##{entry.Name}{entry.WorldId}")) remove = entry;
        }
        if (config.People.Count == 0)
        {
            ImGui.TableNextRow();
            ImGui.TableNextColumn();
            ImGui.TextDisabled("No players added");
        }
        ImGui.EndTable();

        if (remove != null && config.People.Remove(remove)) SavePeople();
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
