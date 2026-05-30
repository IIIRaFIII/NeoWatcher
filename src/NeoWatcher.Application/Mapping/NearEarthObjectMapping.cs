using AutoMapper;
using NeoWatcher.Domain.Dto;
using NeoWatcher.Domain.Entity.NearEarthObject;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace NeoWatcher.Application.Mapping;

public class NearEarthObjectMapping : Profile
{
    public NearEarthObjectMapping() 
    {
        CreateMap<NearEarthObject, NearEarthObjectResponseDto>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id.Value))
            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.Name.Value))
            .ForMember(dest => dest.RelativeVelocity, opt => opt.MapFrom(src => src.RelativeVelocity.Value))
            .ForMember(dest => dest.EstimatedDiameterMin, opt => opt.MapFrom(src => src.EstimatedDiameter.MinMeters))
            .ForMember(dest => dest.EstimatedDiameterMax, opt => opt.MapFrom(src => src.EstimatedDiameter.MaxMeters));
    }
}