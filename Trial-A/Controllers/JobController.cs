using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Trial_A.DTOs.JobDTOs;
using Trial_A.Models;
using Trial_A.Repository.UnitOfWork;

namespace Trial_A.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class JobController : ControllerBase
    {
        readonly IUnitOfWork _UoW;
        readonly IMapper _mapper;

        public JobController(IUnitOfWork uoW, IMapper mapper)
        {
            _UoW = uoW;
            _mapper = mapper;
        }

        [HttpGet("Third-hegest-salary")]
        public async Task<IActionResult> GetjobThird()
        {
            var obj = await _UoW.JobRepo.Thirdhigestsalary();
            if (obj == null) return NotFound("No Object Found");
            return Ok(obj);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> SearchById(int id)
        {
            if (id == null || id == 0) return NotFound("Put an Correct ID !");
            var obj = await _UoW.JobRepo.GetByIDWithCompanyData(id);
            if (obj == null) return NotFound("Not Found !");
            
            return Ok(obj);
        }

        [HttpDelete("Delete")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var obj = await _UoW.JobRepo.GetById(id);
            if (obj == null) return NotFound("Object Not Found !");
            _UoW.JobRepo.Delete(id);
            await _UoW.save();
            return NoContent();
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search(string keyword)
        {
            if (keyword == null || string.IsNullOrWhiteSpace(keyword)) return BadRequest("Put an Keyword to SearchFor !");
            var obj = await _UoW.JobRepo.Search(keyword);
            if (obj == null) return NotFound("Object Not Found !");
            var objdt = _mapper.Map<IEnumerable<JJOBDTO>>(obj);
            return Ok(objdt);
        }

    }
}
