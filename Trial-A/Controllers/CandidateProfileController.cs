using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Trial_A.DTOs.CandidateProfileDTO;
using Trial_A.Models;
using Trial_A.Repository.UnitOfWork;

namespace Trial_A.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CandidateProfileController : ControllerBase
    {
        readonly IUnitOfWork _UoW;
        readonly IMapper _mapper;

        public CandidateProfileController(IUnitOfWork uoW, IMapper mapper)
        {
            _UoW = uoW;
            _mapper = mapper;
        }

        [HttpPut("profile/{id}")]
        public async Task<IActionResult> put(int id, CandidateProfileDTO CP)
        {
            if (id == null || id == 0) return BadRequest();
            var obj = await _UoW.CandidateProfileRepo.GetById(id);
            if (obj == null) return BadRequest("Not Found");
            _mapper.Map(CP, obj);
            await _UoW.CandidateProfileRepo.Update(obj);
            await _UoW.save();
            return NoContent();
        }
    }
}
