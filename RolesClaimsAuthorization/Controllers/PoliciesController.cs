using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi;
using PolicyAuthorizationApi.Models;

namespace PolicyAuthorizationApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]//Any authenticatd users
    public class PoliciesController : ControllerBase
    {
        private static readonly List<Policy> Policies =
            [
                new Policy {Id = 1, PolicyNumber = "POL001", ClientName="Client1", Premium=10000},
                new Policy {Id = 2, PolicyNumber = "POL002", ClientName="Client2", Premium=2000}
            ];
        [HttpGet]
        public IActionResult GetPolicies()
        {
            return Ok(Policies);
        }
        [HttpGet("{id:int}")]
        [Authorize(Policy = "CanViewPolicy")]
        public IActionResult GetPolicyById(int id)
        {
            var policy = Policies.FirstOrDefault(x => x.Id == id);

            if (policy == null)
                return NotFound();

            return Ok(policy);
        }
        [HttpPost]
        [Authorize(Roles ="Admin, Underwriter")]
        public IActionResult CreatePolicy(Policy policy)
        {
            Policies.Add(policy);
            return Ok("Policy created successfully");
        }
        [HttpDelete("{id:int}")]
        [Authorize(Roles = "Admin")]
        public IActionResult DeletePolicy(int id)
        {
            var policy = Policies.FirstOrDefault(p => p.Id == id);

            if (policy == null)
                return NotFound();

            Policies.Remove(policy);
            return Ok("Policy deleted successfully");
        }
    }
}
