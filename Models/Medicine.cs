using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MedicalInventorySystem.Models;

public class Medicine
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    [Display(Name = "Medicine Name")]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(50)]
    public string Category { get; set; } = string.Empty;

    [Required, StringLength(50)]
    [Display(Name = "Batch Number")]
    public string BatchNumber { get; set; } = string.Empty;

    [Range(0, int.MaxValue)]
    public int Quantity { get; set; }

    [Range(typeof(decimal), "0", "9999999")]
    public decimal Price { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Manufacturing Date")]
    public DateTime ManufacturingDate { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Expiry Date")]
    public DateTime ExpiryDate { get; set; }

    [Required, StringLength(100)]
    public string Supplier { get; set; } = string.Empty;

    [NotMapped] public int DaysToExpiry => (ExpiryDate.Date - DateTime.Today).Days;

    [NotMapped]
    public string StockStatus => Quantity == 0 ? "Out of Stock" : Quantity <= 10 ? "Low Stock" : "In Stock";

    [NotMapped]
    public string ExpiryStatus => DaysToExpiry < 0 ? "Expired" : DaysToExpiry <= 30 ? "Expiring Soon" : "Safe";
}
