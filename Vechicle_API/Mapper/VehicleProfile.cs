using AutoMapper;
using Vechicle_API.DTO;
using Vechicle_API.Entities;

namespace Vechicle_API.Mapper
{
    public class VehicleProfile : Profile
    {
        public VehicleProfile()
        {
            CreateMap<Vehicle, VehicleDto>().ReverseMap();
        }
    }
}
