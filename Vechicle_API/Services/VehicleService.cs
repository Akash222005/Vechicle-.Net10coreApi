using AutoMapper;
using Vechicle_API.Contracts;
using Vechicle_API.DTO;
using Vechicle_API.Entities;

namespace Vechicle_API.Services;

public class VehicleService : IVehicleService
{
    private readonly IVehicleRepository _repository;
    private readonly IMapper _mapper;

    public VehicleService(IVehicleRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<int> AddAsync(VehicleDto dto)
    {
        var entity = _mapper.Map<Vehicle>(dto);
        return await _repository.AddAsync(entity);
    }

    public async Task<IEnumerable<VehicleDto>> GetAllAsync()
    {
        var vehicles = await _repository.GetAllAsync();
        return _mapper.Map<IEnumerable<VehicleDto>>(vehicles);
    }

    public async Task<VehicleDto?> GetByIdAsync(int id)
    {
        var vehicle = await _repository.GetByIdAsync(id);
        return vehicle == null ? null : _mapper.Map<VehicleDto>(vehicle);
    }

    public async Task<bool> UpdateAsync(VehicleDto dto)
    {
        var entity = _mapper.Map<Vehicle>(dto);
        return await _repository.UpdateAsync(entity);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        return await _repository.DeleteAsync(id);
    }

    public async Task<PagedResultDto<VehicleDto>> GetAllPagedAsync(
        string? VehicleNumber,
        string? VehicleModel,
        string? VehicleType,
        string? FuelType,
        string? Location,
        bool? IsAvailable,
        int PageNumber,
        int PageSize)
    {
        var result = await _repository.GetAllPagedAsync(
            VehicleNumber,
            VehicleModel,
            VehicleType,
            FuelType,
            Location,
            IsAvailable,
            PageNumber,
            PageSize);

        return new PagedResultDto<VehicleDto>
        {
            Data = _mapper.Map<IEnumerable<VehicleDto>>(result.Data),
            TotalRecords = result.TotalRecords
        };
    }
}


