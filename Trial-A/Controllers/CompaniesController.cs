using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Trial_A.Repository.UnitOfWork;

namespace Trial_A.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompaniesController : ControllerBase
    {
        readonly IUnitOfWork _UoW;

        public CompaniesController(IUnitOfWork uoW)
        {
            _UoW = uoW;
        }

        [HttpGet("most-jobs")]
        public async Task<IActionResult> MostJobs()
        {
            var objj = await _UoW.CompanyRepo.mostJobs();
            return Ok(objj);
        }
    }
}
