using System.ComponentModel.DataAnnotations;

namespace PopryzhenokApp.Models;

public class AgentType
{
    [Key]
    public int ID { get; set; }
    public string Title { get; set; } = null!;
    public string? Image { get; set; }

    public virtual ICollection<Agent> Agents { get; set; } = new List<Agent>();
}
