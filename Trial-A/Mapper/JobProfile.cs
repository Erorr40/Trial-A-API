using AutoMapper;
using Trial_A.DTOs.JobDTOs;
using Trial_A.Models;

namespace Trial_A.Mapper
{
    public class JobProfile : Profile
    {
        public JobProfile()
        {
            CreateMap<JJOBDTO, Job>().ReverseMap();
        }
    }
}
