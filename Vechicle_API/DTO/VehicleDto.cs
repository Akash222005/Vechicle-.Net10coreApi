namespace Vechicle_API.DTO;

public class VehicleDto
{
   
    public int VehicleId { get; set; }
    public string VehicleNumber { get; set; }
    public string VehicleModel { get; set; }
    public string VehicleType { get; set; }
    public string FuelType { get; set; }
    public string Transmission { get; set; }
    public int SeatingCapacity { get; set; }
    public Decimal RentPerDay { get; set; } 
    public string Location { get; set; }
    public bool? IsActive { get; set; }
    public bool? IsAvailable { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime? CreatedDate { get; set; }
    public string? UpdatedBy { get; set; }
    public DateTime? UpdatedDate { get; set; }

}
