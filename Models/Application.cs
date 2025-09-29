namespace JobHuntTracker;

public record Application
{
    public int Id { get; set; }
    public string? Company { get; set; }
    public string? Role { get; set; }
    public string? Location { get; set; }
    public AppStatus Status { get; set; } = AppStatus.Draft; 
    public DateOnly? Date { get; set; }
}

public enum AppStatus
{
    Draft,
    Applied,
    Rejected
}