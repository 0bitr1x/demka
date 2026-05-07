using System.ComponentModel.DataAnnotations;

namespace PopryzhenokApp.Models;

public class Product
{
    [Key]
    public int ID { get; set; }
    public string Title { get; set; } = null!;
    public int? ProductTypeID { get; set; }
    public string ArticleNumber { get; set; } = null!;
    public string? Description { get; set; }
    public string? Image { get; set; }
    public int? ProductionPersonCount { get; set; }
    public int? ProductionWorkshopNumber { get; set; }
    public decimal MinCostForAgent { get; set; }

    public virtual ICollection<ProductSale> ProductSales { get; set; } = new List<ProductSale>();
}
