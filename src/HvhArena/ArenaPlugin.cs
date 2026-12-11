using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Commands;

namespace HvhArena;

public sealed class ArenaPlugin : BasePlugin
{
    public override string ModuleName => "HvH Arena";
    public override string ModuleVersion => "0.1.0";
    public override string ModuleDescription => "Symmetric private-server arena mode";

    public override void Load(bool hotReload)
    {
        AddCommand("css_arena", "Display arena rules", ShowRules);
        RegisterEventHandler<EventRoundStart>(OnRoundStart);
    }

    private void ShowRules(CCSPlayerController? player, CommandInfo command)
    {
        command.ReplyToCommand("[Arena] Same rules for every player. Prototype: standard combat.");
    }

    private HookResult OnRoundStart(EventRoundStart ev, GameEventInfo info)
    {
        Server.PrintToChatAll("[Arena] New round. Same rules for everyone. Type !arena for info.");
        return HookResult.Continue;
    }
}
