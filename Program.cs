using JobHuntTracker.Context;
using JobHuntTracker.UI;
using Spectre.Console;
using static JobHuntTracker.Extensions.Utility;

using var db = new JobHuntDb();
db.Database.EnsureCreated();

IApplicationStore store = new SqliteApplicationStore(db);
var apps = await store.GetAllAsync();

while (true)
{
    AnsiConsole.Clear();
    TableRenderer.RenderTable(apps);

    var action = AnsiConsole.Prompt(
        new SelectionPrompt<string>()
            .Title("[bold]What do you want to do?[/]")
            .AddChoices("Add", "Edit", "Delete", "Quit"));

    switch (action)
    {
        case "Add":
            var added = Flows.AddFlow();
            await store.AddAsync(added);
            apps = await store.GetAllAsync();
            break;

        case "Edit":
            if (Flows.TryPick(apps, out var picked))
            {
                var updated = Flows.EditFlow(picked);
                await store.UpdateAsync(updated);
                apps = await store.GetAllAsync();
                ReplaceInList(apps, updated);
            }
            break;

        case "Delete":
            if (Flows.TryPick(apps, out var toDelete) && 
                AnsiConsole.Confirm($"Delete [red]{Esc(toDelete.Company)} - {Esc(toDelete.Role)}[/]?"))
            {
                await store.DeleteAsync(toDelete.Id);
                apps = await store.GetAllAsync();
            }
            break;

        case "Quit":
            return;
    }
}
