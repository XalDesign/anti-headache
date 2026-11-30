using Dalamud.Configuration;

namespace AntiHeadache;

[Serializable]
public sealed record Person(string Name, uint WorldId, string WorldName);

[Serializable]
public sealed class Configuration : IPluginConfiguration
{
    public int Version { get; set; } = 1;
    public bool HideCast { get; set; } = true;
    public bool HideBuffIcon { get; set; } = true;
    public bool HideText { get; set; } = true;
    public List<Person> People { get; set; } = [];

    public void Save() => Services.PluginInterface.SavePluginConfig(this);
}
