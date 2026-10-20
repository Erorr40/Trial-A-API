using AutoMapper;
using Trial_A.DTOs.CandidateProfileDTO;
using Trial_A.Models;

namespace Trial_A.Mapper
{
    public class CandidateProfileProfile : Profile
    {
        public CandidateProfileProfile()
        {
            CreateMap<CandidateProfile, CandidateProfileDTO>().ReverseMap();
        }
    }
}
