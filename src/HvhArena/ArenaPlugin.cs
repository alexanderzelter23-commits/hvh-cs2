using System.Diagnostics;
using CounterStrikeSharp.API;
using CounterStrikeSharp.API.Core;
using CounterStrikeSharp.API.Modules.Commands;

namespace HvhArena;

public sealed class ArenaPlugin : BasePlugin
{
    public override string ModuleName => "HvH Arena";
    public override string ModuleVersion => "0.2.0";
    public override string ModuleDescription => "Symmetric private-server arena mode";
    private const int ArenaHealth = 150;
    private const int HealAmount = 40;
    private const double CooldownSeconds = 30;
    private readonly Dictionary<ulong, long> lastHeal = new();

    public override void Load(bool hotReload)
    {
        AddCommand("css_arena", "Display arena rules", ShowRules);
        AddCommand("css_heal", "Restore up to 40 HP", Heal);
        RegisterEventHandler<EventRoundStart>(OnRoundStart);
        RegisterEventHandler<EventPlayerSpawn>(OnSpawn);
        RegisterEventHandler<EventPlayerDisconnect>(OnDisconnect);
    }

    private void ShowRules(CCSPlayerController? player, CommandInfo command)
    {
        command.ReplyToCommand("[Arena] 150 HP on spawn. !heal restores up to 40 HP every 30 seconds. Same rules for everyone.");
    }

    private HookResult OnRoundStart(EventRoundStart ev, GameEventInfo info)
    {
        lastHeal.Clear();
        Server.PrintToChatAll("[Arena] New round. Type !arena for rules or !heal to restore HP.");
        return HookResult.Continue;
    }

    private HookResult OnSpawn(EventPlayerSpawn ev, GameEventInfo info)
    {
        var player = ev.Userid;
        Server.NextFrame(() =>
        {
            if (player is not { IsValid: true, PawnIsAlive: true }) return;
            var pawn = player.PlayerPawn.Value;
            if (pawn is not { IsValid: true }) return;
            pawn.MaxHealth = ArenaHealth;
            pawn.Health = ArenaHealth;
            Utilities.SetStateChanged(pawn, "CBaseEntity", "m_iMaxHealth");
            Utilities.SetStateChanged(pawn, "CBaseEntity", "m_iHealth");
        });
        return HookResult.Continue;
    }

    private HookResult OnDisconnect(EventPlayerDisconnect ev, GameEventInfo info)
    {
        // Keep cooldowns until the round ends so reconnecting does not reset them.
        return HookResult.Continue;
    }

    private void Heal(CCSPlayerController? player, CommandInfo command)
    {
        if (player is not { IsValid: true, PawnIsAlive: true }) return;
        var pawn = player.PlayerPawn.Value;
        if (pawn is not { IsValid: true } || pawn.Health <= 0) return;
        if (pawn.Health >= ArenaHealth)
        {
            command.ReplyToCommand("[Arena] Already at full health.");
            return;
        }
        var now = Stopwatch.GetTimestamp();
        if (lastHeal.TryGetValue(player.SteamID, out var previous))
        {
            var elapsed = Stopwatch.GetElapsedTime(previous, now).TotalSeconds;
            if (elapsed < CooldownSeconds)
            {
                command.ReplyToCommand($"[Arena] Heal ready in {Math.Ceiling(CooldownSeconds - elapsed)}s.");
                return;
            }
        }
        pawn.Health = Math.Min(ArenaHealth, pawn.Health + HealAmount);
        Utilities.SetStateChanged(pawn, "CBaseEntity", "m_iHealth");
        lastHeal[player.SteamID] = now;
        command.ReplyToCommand($"[Arena] Health: {pawn.Health}/{ArenaHealth}");
    }
}
