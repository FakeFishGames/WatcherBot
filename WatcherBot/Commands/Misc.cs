using System;
using System.Reflection;
using System.Threading.Tasks;
using DisCatSharp.CommandsNext;
using DisCatSharp.CommandsNext.Attributes;
using WatcherBot.Utils;

namespace WatcherBot.Commands;

// ReSharper disable once UnusedType.Global
[Hidden]
public class MiscCommandModule : BaseCommandModule
{
    public MiscCommandModule() { }

    [Command("version")]
    [Description("Print current version")]
    public Task Version(CommandContext context)
        => context.RespondAsync($"Version: {Assembly.GetExecutingAssembly().GetName().Version}");

    [Command("trash")]
    [Description("garbaggio")]
    public Task Trash(CommandContext context) =>
        throw new Exception("test exception");

    [Command("sus")]
    [Description("smh my head")]
    public async Task Sus(CommandContext context) =>
        await context.RespondDmAsync("https://tenor.com/view/keanu-reeves-knife-gif-19576998");

    [Command("bezos")]
    [Description("ffs")]
    public async Task Bezos(CommandContext context) =>
        await context.RespondDmAsync("please shut the fuck up");

    [Command("balls")]
    [Description("balls")]
    public async Task Balls(CommandContext context) =>
        await context.RespondAsync("https://tenor.com/view/balls-bouncing-chungus-get-real-get-fake-gif-18099820");

    [Command("warn")]
    [Aliases("warnings", "warning")]
    [Description("warning disclaimer")]
    public async Task Warning(CommandContext context, [Description("useless fluff")] params string[] fluff) =>
        await context.RespondAsync("!warn and !warnings are Dyno commands and Dyno has now moved all commands into slash commands, try /warn or /warnings instead.");

    [Command("chiho")]
    [Description("kill chiho")]
    public async Task Chiho(CommandContext context)
    {
        const ulong chihoId = 992178127516205116;
        if (context.Guild is not { } guild)
        {
            await context.RespondAsync("who?");
            return;
        }

        if (await guild.GetMemberAsync(chihoId) is { CommunicationDisabledUntil: not null }) { return; }

        await guild.TimeoutAsync(chihoId, TimeSpan.FromSeconds(10), "cringe (democracy)");
        await context.RespondAsync($"<@{chihoId}> https://tenor.com/b18Ql.gif");
    }
}
