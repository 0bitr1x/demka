using System.ComponentModel.DataAnnotations;

namespace PopryzhenokApp.Models;

public class ProductSale
{
    [Key]
    public int ID { get; set; }
    public int AgentID { get; set; }
    public int ProductID { get; set; }
    public DateTime SaleDate { get; set; }
    public int ProductCount { get; set; }

    public virtual Agent Agent { get; set; } = null!;
    public virtual Product Product { get; set; } = null!;
}
