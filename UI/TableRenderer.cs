using Spectre.Console;
using JobHuntTracker.Extensions;

namespace JobHuntTracker.UI;

public static class TableRenderer
{
    public static void RenderTable(List<Application> items)
    {
        var table = new Table { Border = TableBorder.Heavy, Expand = true, ShowRowSeparators = true };
        table.Title("[bold]Job Hunt Tracker[/]");
        table.AddColumn(new TableColumn("ID").LeftAligned().NoWrap());
        table.AddColumn(new TableColumn("Company").NoWrap());
        table.AddColumn(new TableColumn("Role").NoWrap());
        table.AddColumn(new TableColumn("Location").NoWrap());
        table.AddColumn(new TableColumn("Status").NoWrap());
        table.AddColumn(new TableColumn("Applied").RightAligned().NoWrap());

        var today = DateOnly.FromDateTime(DateTime.Now);

        foreach (var a in items
            .OrderByDescending(x => x.Id))
        {
            var applied = a.Date?.ToString("yyyy-MM-dd") ?? "";

            table.AddRow(
                a.Id.ToString(),
                Markup.Escape(a.Company),
                Markup.Escape(a.Role),
                Markup.Escape(a.Location),
                StatusTag(a.Status),
                applied
            );
        }

        if (items.Count == 0)
            table.AddRow("-", "[grey]No applications yet[/]", "", "", "", "");

        AnsiConsole.Write(table);
        AnsiConsole.WriteLine();
    }
    private static string StatusTag(AppStatus s) => s switch
    {
        AppStatus.Draft => "[grey]Draft[/]",
        AppStatus.Applied => "[deepskyblue1]Applied[/]",
        AppStatus.Rejected => "[red]Rejected[/]",
        _ => s.ToString()
    };
}