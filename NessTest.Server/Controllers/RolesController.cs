using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;
using NessTest.Server.Services.Interfaces;
using TestApp.Controllers;

namespace NessTest.Server.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [EnableCors(policyName: "CorsPolicy")]
    public class RolesController : ControllerBase
    {

        private readonly IRolesService _rolesService;
        private readonly ILogger<RolesController> _logger;

        public RolesController(IRolesService rolesService, ILogger<RolesController> logger)
        {
            _rolesService = rolesService ?? throw new ArgumentNullException(nameof(rolesService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }
       
        [HttpGet]
        public IActionResult GetAll()
        {
            try
            {
                _logger.LogInformation("API Call: GetAll roles");
                var roles = _rolesService.GetAllRoles(); 
                return Ok(roles);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetAll roles API");
                return StatusCode(500, new ProblemDetails { Title = "Internal Server Error", Detail = ex.Message });
            }
        }

        // GET: api/roles/{code}
        [HttpGet("{code:int}")]
        public IActionResult GetByCode(int code)
        {
            try
            {
                _logger.LogInformation("API Call: Get role with Code {Code}", code);
                var role = _rolesService.GetRoleByCode(code);
                if (role == null)
                {
                    _logger.LogWarning("Role with Code {Code} not found", code);
                    return NotFound(new { Message = $"Role with Code {code} not found." });
                }
                return Ok(role);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in Get role by Code API");
                return StatusCode(500, new ProblemDetails
                {
                    Title = "Internal Server Error",
                    Detail = ex.Message
                });
            }
        }
    }
}
