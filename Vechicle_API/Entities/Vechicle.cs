using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Vechicle_API.Entities;

[Table("VechicleMaster")]

public class Vechicle
{
    [Key]
    public int VehicleId { get; set; }
    [Required]
    [StringLength(20)]
    public string VehicleNumber { get; set; }
    [Required]
    [StringLength(100)]
    public string VehicleModel { get; set; }
    [Required]
    [StringLength(50)]
    public string VehicleType { get; set; }
    [Required]
    [StringLength(20)]
    public string FuelType { get; set; }
    [Required]
    [StringLength(20)]
    public string Transmission { get; set; }
    [Required]
    public int SeatingCapacity { get; set; }
    [Required]
    [Column(TypeName = "decimal(18,2)")]
    public decimal RentPerDay { get; set; }
    [Required]
    [StringLength(50)]
    public string Location { get; set; }
    public bool? IsAvailable { get; set; }
    public bool? IsActive { get; set; }
    [StringLength(100)]
    public string? CreatedBy { get; set; }
    public DateTime? CreatedDate { get; set; }
    [StringLength(100)]
    public string? UpdatedBy { get; set; }
    public DateTime? UpdatedDate { get; set; }
}
