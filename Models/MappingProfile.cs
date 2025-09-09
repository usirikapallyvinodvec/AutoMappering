using AutoMapper;

namespace AutoMappering.Models
{
    public class MappingProfile:Profile
    {
        public MappingProfile() 
        {
            //CreateMap<Emp,EmpDTO>();
            //CreateMap<EmpDTO,Emp>();

            CreateMap<Emp, EmpDTO>()
                .ForMember(temp=>temp.FullName,act=>act.MapFrom(E=>E.Name))
                 .ForMember(temp => temp.EmailId, act => act.MapFrom(E => E.Email));

            CreateMap<EmpDTO, Emp>()
                   .ForMember(temp => temp.Name, act => act.MapFrom(E => E.FullName))
                   .ForMember(temp => temp.Email, act => act.MapFrom(E => E.EmailId));

        }
    }
}
