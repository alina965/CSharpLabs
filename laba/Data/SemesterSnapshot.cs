using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace laba.Data;

[Table("semester_snapshots")]
[PrimaryKey(nameof(SessionId), nameof(Day))]
public class SemesterSnapshot
{
    [Column("session_id")]
    public Guid SessionId { get; set; }
    
    [Column("day")]
    public int Day { get; set; }
    
    [Required]
    [Column("state", TypeName = "jsonb")]
    public string State { get; set; } = "";
    
    [Column("saved_at")]
    public DateTime SavedAt { get; set; } = DateTime.UtcNow;
}
