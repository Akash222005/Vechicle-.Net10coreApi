using Vechicle_API.DTO;
namespace Vechicle_API.Contracts
{

    public interface IVehicleService
    {
        Task<int> AddAsync(VehicleDto dto);

        Task<IEnumerable<VehicleDto>> GetAllAsync();

        Task<VehicleDto?> GetByIdAsync(int id);

        Task<bool> UpdateAsync(VehicleDto dto);

        Task<bool> DeleteAsync(int id);

        Task<PagedResultDto<VehicleDto>> GetAllPagedAsync(
            string? VehicleNumber,
            string? VehicleModel,
            string? VehicleType,
            string? FuelType,
            string? Location,
            bool? IsAvailable,
            int PageNumber,
            int PageSize);
    }
}