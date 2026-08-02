using Vechicle_API.Contracts;
using Vechicle_API.Data;
using Vechicle_API.DTO;
using Vechicle_API.Entities;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Moq;
using System.Data;
using System.Diagnostics.Metrics;
using System.Numerics;
using System.Reflection.Emit;

namespace Vechicle_API.Repository;

public class VehicleRepositories : IVehicleRepository
{

    private readonly AppDbContext _dbContext;

    public VehicleRepositories(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<int> AddAsync(Vehicle vechicle)
    {
        var result = await _dbContext.Database.ExecuteSqlRawAsync(
            @"EXEC sp_VehicleMaster_Insert
                @VehicleNumber,
                @VehicleModel,
                @VehicleType,
                @FuelType,
                @Transmission,
                @SeatingCapacity,
                @RentPerDay,
                @Location,
                @IsAvailable",

            new SqlParameter("@VehicleNumber", vechicle.VehicleNumber),
            new SqlParameter("@VehicleModel", vechicle.VehicleModel),
            new SqlParameter("@VehicleType", vechicle.VehicleType),
            new SqlParameter("@FuelType", vechicle.FuelType),
            new SqlParameter("@Transmission", vechicle.Transmission),
            new SqlParameter("@SeatingCapacity", vechicle.SeatingCapacity),
            new SqlParameter("@RentPerDay", vechicle.RentPerDay),
            new SqlParameter("@Location", vechicle.Location),
            new SqlParameter("@IsAvailable", (object?)vechicle.IsAvailable ?? DBNull.Value)
        );

        return result;
    }

    public async Task<bool> UpdateAsync(Vehicle vechicle)
    {
        var affectedRows = await _dbContext.Database.ExecuteSqlRawAsync(
            @"EXEC sp_VehicleMaster_Update
                @VehicleId,
                @VehicleNumber,
                @VehicleModel,
                @VehicleType,
                @FuelType,
                @Transmission,
                @SeatingCapacity,
                @RentPerDay,
                @Location,
                @IsAvailable,
                @IsActive",

            new SqlParameter("@VehicleId", vechicle.VehicleId),
            new SqlParameter("@VehicleNumber", vechicle.VehicleNumber),
            new SqlParameter("@VehicleModel", vechicle.VehicleModel),
            new SqlParameter("@VehicleType", vechicle.VehicleType),
            new SqlParameter("@FuelType", vechicle.FuelType),
            new SqlParameter("@Transmission", vechicle.Transmission),
            new SqlParameter("@SeatingCapacity", vechicle.SeatingCapacity),
            new SqlParameter("@RentPerDay", vechicle.RentPerDay),
            new SqlParameter("@Location", vechicle.Location),
            new SqlParameter("@IsAvailable", (object?)vechicle.IsAvailable ?? DBNull.Value),
            new SqlParameter("@IsActive", (object?)vechicle.IsActive ?? DBNull.Value)
        );

        return affectedRows > 0;
    }

    public async Task<Vehicle?> GetByIdAsync(int id)
    {
        var vehicles = await _dbContext.Vehicle
            .FromSqlRaw(
                @"EXEC sp_VehicleMaster_GetById @VehicleId",
                new SqlParameter("@VehicleId", id))
            .AsNoTracking()
            .ToListAsync();

        return vehicles.FirstOrDefault();
    }

    public async Task<IEnumerable<Vehicle>> GetAllAsync()
    {
        return await _dbContext.Vehicle
            .FromSqlRaw(@"EXEC sp_VehicleMaster_GetAll")
            .ToListAsync();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var affectedRows = await _dbContext.Database.ExecuteSqlRawAsync(
            @"EXEC sp_VehicleMaster_Delete @VehicleId",
            new SqlParameter("@VehicleId", id));

        return affectedRows > 0;
    }

    public async Task<PagedResultDto<Vehicle>> GetAllPagedAsync(
        string? VehicleNumber,
        string? VehicleModel,
        string? VehicleType,
        string? FuelType,
        string? Location,
        bool? IsAvailable,
        int PageNumber,
        int PageSize)
    {
        using var connection = _dbContext.Database.GetDbConnection();
        await connection.OpenAsync();

        using var command = connection.CreateCommand();
        command.CommandText = "sp_VehicleMaster_GetAllPaged";
        command.CommandType = CommandType.StoredProcedure;

        command.Parameters.Add(new SqlParameter("@VehicleNumber", (object?)VehicleNumber ?? DBNull.Value));
        command.Parameters.Add(new SqlParameter("@VehicleModel", (object?)VehicleModel ?? DBNull.Value));
        command.Parameters.Add(new SqlParameter("@VehicleType", (object?)VehicleType ?? DBNull.Value));
        command.Parameters.Add(new SqlParameter("@FuelType", (object?)FuelType ?? DBNull.Value));
        command.Parameters.Add(new SqlParameter("@Location", (object?)Location ?? DBNull.Value));
        command.Parameters.Add(new SqlParameter("@IsAvailable", (object?)IsAvailable ?? DBNull.Value));
        command.Parameters.Add(new SqlParameter("@PageNumber", PageNumber));
        command.Parameters.Add(new SqlParameter("@PageSize", PageSize));

        using var reader = await command.ExecuteReaderAsync();

        var vehicles = new List<Vehicle>();

        while (await reader.ReadAsync())
        {
            vehicles.Add(new Vehicle
            {
                VehicleId = reader.GetInt32(0),
                VehicleNumber = reader.GetString(1),
                VehicleModel = reader.GetString(2),
                VehicleType = reader.GetString(3),
                FuelType = reader.GetString(4),
                Transmission = reader.GetString(5),
                SeatingCapacity = reader.GetInt32(6),
                RentPerDay = reader.GetDecimal(7),
                Location = reader.GetString(8),
                IsAvailable = reader.IsDBNull(9) ? null : reader.GetBoolean(9),
                IsActive = reader.IsDBNull(10) ? null : reader.GetBoolean(10),
                CreatedBy = reader.IsDBNull(11) ? null : reader.GetString(11),
                CreatedDate = reader.IsDBNull(12) ? null : reader.GetDateTime(12),
                UpdatedBy = reader.IsDBNull(13) ? null : reader.GetString(13),
                UpdatedDate = reader.IsDBNull(14) ? null : reader.GetDateTime(14)
            });
        }

        await reader.NextResultAsync();

        int totalRecords = 0;
        if (await reader.ReadAsync())
        {
            totalRecords = reader.GetInt32(0);
        }

        return new PagedResultDto<Vehicle>
        {
            Data = vehicles,
            TotalRecords = totalRecords
        };
    }
}
