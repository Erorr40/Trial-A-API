using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Trial_A.DTOs.ApplicationDTOs;
using Trial_A.Models;
using Trial_A.Repository.UnitOfWork;

namespace Trial_A.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApplicationController : ControllerBase
    {
        readonly IUnitOfWork _UoW;
        readonly IMapper _mapper;

        public ApplicationController(IUnitOfWork uoW, IMapper mapper)
        {
            _UoW = uoW;
            _mapper = mapper;
        }

        [HttpPatch("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> pat(ApplicationStatus status, int id)
        {
            if (id == null || status == null) return BadRequest();
            var obj =await _UoW.ApplicationRepo.GetById(id);
            if (obj == null) return NotFound("Application Not Found !");
            obj.Status = status;
            await _UoW.ApplicationRepo.Update(obj);
            await _UoW.save();
            return Ok("Patched !");
        }

        [Authorize(Roles = "Candidate")]
        [HttpGet]
        public async Task<IActionResult> Getall()
        {
            var obj = await _UoW.ApplicationRepo.GetAll();
            var objDTO = _mapper.Map<IEnumerable<ApplicationDTO>>(obj);
            return Ok(objDTO);
        }

    }
}
