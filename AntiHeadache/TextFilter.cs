using Dalamud.Game.Chat;
using Dalamud.Game.Gui.FlyText;
using Dalamud.Game.Text;
using Dalamud.Game.Text.SeStringHandling;

namespace AntiHeadache;

/// <summary>Hides floating text and battle log lines that remain when the buff starts or ends.</summary>
internal sealed class TextFilter : IDisposable
{
    private readonly Configuration config;
    private readonly PeopleList people;
    private readonly string statusName;

    internal int Hidden { get; private set; }

    internal TextFilter(Configuration config, PeopleList people)
    {
        this.config = config;
        this.people = people;
        statusName = Services.Data.GetExcelSheet<Lumina.Excel.Sheets.Status>()
            .GetRow(Skill.Peloton.StatusIds[0]).Name.ExtractText();
        Services.FlyText.FlyTextCreated += OnFlyText;
        Services.Chat.ChatMessage += OnChat;
    }

    // shortcut: these events carry no caster, so a Peloton from someone else within this window is hidden
    // too; read the caster from the log message once several people are involved.
    private bool Active => config.HideText && DateTime.UtcNow - people.LastMatch < Skill.Peloton.Duration + TimeSpan.FromSeconds(5);

    private void OnFlyText(ref FlyTextKind kind, ref int val1, ref int val2, ref SeString text1, ref SeString text2,
        ref uint color, ref uint icon, ref uint damageTypeIcon, ref float yOffset, ref bool handled)
    {
        if (icon != Skill.Peloton.StatusIconId || !Active) return;
        handled = true;
        Hidden++;
    }

    private void OnChat(IHandleableChatMessage message)
    {
        // Battle log only, so people can still talk about Peloton in chat.
        if (message.LogKind is not (XivChatType.Action or XivChatType.GainBuff or XivChatType.LoseBuff)) return;
        if (!Active || !message.Message.TextValue.Contains(statusName, StringComparison.OrdinalIgnoreCase)) return;
        message.PreventOriginal();
        Hidden++;
    }

    public void Dispose()
    {
        Services.FlyText.FlyTextCreated -= OnFlyText;
        Services.Chat.ChatMessage -= OnChat;
    }
}
