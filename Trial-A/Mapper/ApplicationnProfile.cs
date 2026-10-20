using AutoMapper;
using Trial_A.DTOs.ApplicationDTOs;
using Trial_A.Models;

namespace Trial_A.Mapper
{
    public class ApplicationnProfile : Profile
    {
        public ApplicationnProfile() {
            CreateMap<application, ApplicationDTO>().ReverseMap();
        }
    }
}
