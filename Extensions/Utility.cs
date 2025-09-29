using Spectre.Console;
using System.Globalization;

namespace JobHuntTracker.Extensions;
public static class Utility
{
    public static string Esc(string? s) => Markup.Escape(s ?? "");

    public static ValidationResult Required(string s) =>
        string.IsNullOrWhiteSpace(s) ? ValidationResult.Error("Required.") : ValidationResult.Success();

    public static DateOnly? PromptDate(string title, bool allowEmpty)
    {
        var s = AnsiConsole.Prompt(new TextPrompt<string>(title).AllowEmpty());
        if (string.IsNullOrWhiteSpace(s)) return allowEmpty ? null : PromptDate(title, allowEmpty);

        if (DateOnly.TryParseExact(s, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var d))
            return d;

        AnsiConsole.MarkupLine("[red]Invalid date. Use yyyy-MM-dd[/]");
        return PromptDate(title, allowEmpty);
    }

    public static AppStatus PromptStatus(AppStatus current)
    {
        var choice = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title($"Status ([grey]current: {current}[/]):")
                .AddChoices(Enum.GetNames<AppStatus>()));
        return Enum.Parse<AppStatus>(choice);
    }

    public static DateOnly? PromptAppliedDate(string? title = null)
    {
        var choice = AnsiConsole.Prompt(
            new SelectionPrompt<string>()
                .Title(title ?? "Applied on:")
                .AddChoices("Today", "Enter date", "Leave empty"));

        return choice switch
        {
            "Today" => DateOnly.FromDateTime(DateTime.Now),
            "Enter date" => PromptDateExact("Enter date (yyyy-MM-dd):"),
            _ => null
        };
    }

    private static DateOnly? PromptDateExact(string title)
    {
        while(true)
        {
            var s = AnsiConsole.Prompt(new TextPrompt<string>(title).AllowEmpty());
            if (string.IsNullOrWhiteSpace(s)) return null;
            if (DateOnly.TryParseExact(s, "yyyy-MM-dd", CultureInfo.InvariantCulture,
                                        DateTimeStyles.None, out var d))
                return d;

            AnsiConsole.MarkupLine("[red]Invalid date. Use yyyy-MM-dd[/]");
        }
    }

    public static string AskEdit(string label, string current, bool allowEmpty = false)
    {
        var s = AnsiConsole.Prompt(new TextPrompt<string>($"{label} ([grey]{Markup.Escape(current)}[/])").AllowEmpty());
        return string.IsNullOrWhiteSpace(s) ? (allowEmpty ? "" : current) : s.Trim();
    }

    public static string StatusTag(AppStatus status) => status switch
    {
        AppStatus.Draft => "[grey]Draft[/]",
        AppStatus.Applied => "[deepskyblue]Applied[/]",
        AppStatus.Rejected => "[red]Rejected[/]",
        _ => status.ToString()
    };

    public static void ReplaceInList(List<Application> list, Application updated)
    {
        var i = list.FindIndex(x => x.Id == updated.Id);
        if (i >= 0) list[i] = updated;
    }
}
