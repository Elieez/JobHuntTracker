using Spectre.Console;
using static JobHuntTracker.Extensions.Utility;

namespace JobHuntTracker.UI;

public static class Flows
{
    public static Application AddFlow()
    {
        var company = AnsiConsole.Prompt(new TextPrompt<string>("Company:").Validate(Required));
        var role = AnsiConsole.Prompt(new TextPrompt<string>("Role:").Validate(Required));
        var location = AnsiConsole.Prompt(new TextPrompt<string>("Location:").AllowEmpty());
        var status = PromptStatus(AppStatus.Draft);
        var applied = PromptAppliedDate();


        return new Application
        {
            Company = company,
            Role = role,
            Location = location,
            Status = status,
            Date = applied
        };
    }

    public static Application EditFlow(Application a)
    {
        var company = AskEdit("Company", a.Company);
        var role = AskEdit("Role", a.Role);
        var location = AskEdit("Location", a.Location);
        var status = PromptStatus(a.Status);
        var applied = PromptAppliedDate($"Applied on ([grey]{a.Date?.ToString("yyyy-MM-dd") ?? "empty"}[/]):");

        return a with { Company = company, Role = role, Location = location, Status = status, Date = applied };
    }

    public static bool TryPick(List<Application> items, out Application picked)
    {
        picked = default!;
        if (items.Count == 0)
        {
            AnsiConsole.MarkupLine("[yellow]No applications yet.[/]");
            Thread.Sleep(700);
            return false;
        }

        picked = AnsiConsole.Prompt(
            new SelectionPrompt<Application>()
                .Title("Pick an application:")
                .PageSize(12)
                .UseConverter(a =>
                     $"{Esc($"[{a.Id}]")} {Esc(a.Company)} — {Esc(a.Role)}  ([grey]{a.Status}[/], {a.Date?.ToString("yyyy-MM-dd") ?? "--"})")
                .AddChoices(items.OrderByDescending(x => x.Date ?? DateOnly.MinValue)));
        return true;
    }
}