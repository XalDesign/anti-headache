using Dalamud.Bindings.ImGui;
using Dalamud.Game.ClientState.Objects.SubKinds;
using Dalamud.Interface.Windowing;

namespace AntiHeadache;

internal sealed class ConfigWindow(Plugin plugin) : Window("Anti Headache", ImGuiWindowFlags.AlwaysAutoResize)
{
    public override void Draw()
    {
        var config = plugin.Config;

        ImGui.TextUnformatted("Von wem ausblenden?");
        Person? remove = null;
        foreach (var person in config.People)
        {
            if (ImGui.SmallButton($"Entfernen##{person.Name}{person.WorldId}")) remove = person;
            ImGui.SameLine();
            ImGui.TextUnformatted($"{person.Name} @ {person.WorldName}");
        }
        if (remove != null && config.People.Remove(remove)) config.Save();

        var target = Services.Targets.Target as IPlayerCharacter;
        if (target?.EntityId == Services.Objects.LocalPlayer?.EntityId) target = null;
        ImGui.BeginDisabled(target == null);
        if (ImGui.Button(target == null ? "Erst einen Spieler anvisieren" : $"{target.Name.TextValue} hinzufügen###add") && target != null)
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
        ImGui.TextUnformatted("Peloton ausblenden:");
        var cast = config.HideCast;
        if (ImGui.Checkbox("Animation, Effekt und Sound", ref cast)) { config.HideCast = cast; config.Save(); }
        var buff = config.HideBuffIcon;
        if (ImGui.Checkbox("Buff-Symbol (eigene Leiste und Gruppenliste)", ref buff)) { config.HideBuffIcon = buff; config.Save(); }
        var text = config.HideText;
        if (ImGui.Checkbox("Flugtext und Kampflog", ref text)) { config.HideText = text; config.Save(); }

        ImGui.Separator();
        ImGui.TextUnformatted($"Pelotons gesehen: {plugin.Casts.Seen}, versteckt: {plugin.Casts.Hidden}");
        ImGui.TextUnformatted(plugin.Buffs == null
            ? "Buff-Anzeige: nicht verfügbar (siehe /xllog)"
            : $"Buff-Anzeige: Listen {plugin.Buffs.ListHits}, eigene Leiste {plugin.Buffs.OwnBarHits}");
        ImGui.TextUnformatted($"Texte versteckt: {plugin.Texts.Hidden}");
    }
}
