namespace SproutNET10;

public class Plant
{
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string ImageSource { get; set; } = "default_plant.jpg";
    public DateTime ReminderDate { get; set; }
    public int Interval { get; set; }
    public bool RemindersEnabled { get; set; }
}