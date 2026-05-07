using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace PopryzhenokApp.Models;

public class Agent
{
    [Key]
    public int ID { get; set; }
    public string Title { get; set; } = null!;
    public int AgentTypeID { get; set; }
    public string? Address { get; set; }
    public string INN { get; set; } = null!;
    public string? KPP { get; set; }
    public string? DirectorName { get; set; }
    public string Phone { get; set; } = null!;
    public string? Email { get; set; }
    public string? Logo { get; set; }
    public int Priority { get; set; }

    public virtual AgentType AgentType { get; set; } = null!;
    public virtual ICollection<ProductSale> ProductSales { get; set; } = new List<ProductSale>();
}
