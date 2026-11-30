using Dalamud.Game.Command;
using Dalamud.Interface.Windowing;
using Dalamud.Plugin;

namespace AntiHeadache;

public sealed class Plugin : IDalamudPlugin
{
    private const string Command = "/headache";
    private readonly WindowSystem windows = new("AntiHeadache");
    private readonly ConfigWindow window;

    internal Configuration Config { get; }
    internal CastFilter Casts { get; }
    internal BuffFilter? Buffs { get; }
    internal TextFilter Texts { get; }

    public Plugin(IDalamudPluginInterface pluginInterface)
    {
        pluginInterface.Create<Services>();
        Config = pluginInterface.GetPluginConfig() as Configuration ?? new Configuration();
        var people = new PeopleList(Config);

        Casts = new CastFilter(Config, people);
        Texts = new TextFilter(Config, Casts);
        try
        {
            Buffs = new BuffFilter(Config, people);
        }
        catch (Exception e)
        {
            Services.Log.Error(e, "Buff filter unavailable, the rest keeps working");
        }

        window = new ConfigWindow(this);
        windows.AddWindow(window);
        Services.Commands.AddHandler(Command, new CommandInfo((_, _) => window.Toggle()) { HelpMessage = "Öffnet Anti Headache." });
        pluginInterface.UiBuilder.Draw += windows.Draw;
        pluginInterface.UiBuilder.OpenMainUi += window.Toggle;
        pluginInterface.UiBuilder.OpenConfigUi += window.Toggle;
    }

    public void Dispose()
    {
        var ui = Services.PluginInterface.UiBuilder;
        ui.Draw -= windows.Draw;
        ui.OpenMainUi -= window.Toggle;
        ui.OpenConfigUi -= window.Toggle;
        Services.Commands.RemoveHandler(Command);
        windows.RemoveAllWindows();
        Buffs?.Dispose();
        Texts.Dispose();
        Casts.Dispose();
    }
}
