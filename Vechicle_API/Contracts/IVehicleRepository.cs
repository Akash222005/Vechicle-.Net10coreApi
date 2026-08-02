using Vechicle_API.DTO;
using Vechicle_API.Entities;
namespace Vechicle_API.Contracts;

public interface IVehicleRepository
{
    Task<int> AddAsync(Vehicle vechicle);
    Task<IEnumerable<Vehicle>> GetAllAsync();
    Task<Vehicle?> GetByIdAsync(int id);
    Task<bool> UpdateAsync(Vehicle customer);
    Task<bool> DeleteAsync(int id);
    Task<PagedResultDto<Vehicle>> GetAllPagedAsync(
        string? VehicleNumber,
        string? VehicleModel,
        string? VehicleType,
        string? FuelType,
        string? Location,
        bool? IsAvailable,
        int PageNumber,
        int PageSize
    );
}
