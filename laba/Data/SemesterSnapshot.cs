namespace laba.Data;

public class SemesterSnapshot
{
    public Guid SessionId { get; set; }
    public int Day { get; set; }
    public string State { get; set; } = "";
    public DateTime SavedAt { get; set; }
}
