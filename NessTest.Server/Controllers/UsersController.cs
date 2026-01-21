using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Cors;
using Entities.Dbo;
using NessTest.Server.Models;
using Microsoft.Extensions.Logging;
using NessTest.Server.Services.Interfaces;
using Azure.Core;
using Models;


namespace TestApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [EnableCors(policyName: "CorsPolicy")]
    public class UsersController : ControllerBase
    {
        private readonly IUsersService _userService;
        private readonly ILogger<UsersController> _logger;

        public UsersController(IUsersService userService, ILogger<UsersController> logger)
        {
            _userService = userService ?? throw new ArgumentNullException(nameof(userService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// return all users
        /// </summary>
        [HttpGet]
        public IActionResult GetAll()
        {
            try
            {
                _logger.LogInformation("API Call: GetAll users");

                IList<UserItem> users = _userService.GetAllUsers();

                _logger.LogInformation("Returning {Count} users.", users.Count);
                return Ok(users);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetAll users API");
                return StatusCode(500, new ProblemDetails
                {
                    Title = "Internal Server Error",
                    Detail = ex.Message
                });
            }
        }

        /// <summary>
        /// return user by ID
        /// </summary>
        [HttpGet("{id}")]
        public IActionResult GetById(string id)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                _logger.LogWarning("GetById called with null or empty ID");
                return BadRequest(new ProblemDetails { Title = "Invalid ID", Detail = "ID cannot be null or empty." });
            }

            try
            {
                _logger.LogInformation("API Call: Get user by ID {UserId}", id);

                var user = _userService.GetUserById(id);

                if (user == null)
                {
                    _logger.LogWarning("User with ID {UserId} not found", id);
                    return NotFound(new ProblemDetails { Title = "User Not Found", Detail = $"User with ID {id} does not exist." });
                }

                _logger.LogInformation("Returning user with ID {UserId}", id);
                return Ok(user);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in GetById API for user ID {UserId}", id);
                return StatusCode(500, new ProblemDetails
                {
                    Title = "Internal Server Error",
                    Detail = ex.Message
                });
            }
        }

        /// <summary>
        /// Search users by optional filters (role, username)
        /// </summary>
        [HttpGet("search")]
        public IActionResult Search([FromQuery] string? username ,[FromQuery] string? positionName )
        {
            try
            {
                _logger.LogInformation(
                    "API Call: Search users | Role: {Role}, Username: {Username}",
                    positionName, username);

                var users = _userService.SearchUsers( username , positionName);

                _logger.LogInformation("Search returned {Count} users", users.Count);
                return Ok(users);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in Search users API");
                return StatusCode(500, new ProblemDetails
                {
                    Title = "Internal Server Error",
                    Detail = ex.Message
                });
            }
        }

        /// <summary>
        /// Create a new user
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] UserRequest request)
        {
            if (request == null)
            {
                _logger.LogWarning("Create called with null request");
                return BadRequest(new ProblemDetails
                {
                    Title = "Invalid Request",
                    Detail = "Request body cannot be null."
                });
            }

            try
            {
                _logger.LogInformation("API Call: Create user | UserId: {UserId}", request.Id);

                var createdUser = await _userService.CreateUserAsync(request);

                _logger.LogInformation("User created successfully | ID: {UserId}", createdUser.Id);

                return Ok(new
                {
                    Message = $"User with ID {createdUser.Id} was Created successfully."
                });
            }
            catch (ArgumentException argEx)
            {
                // validation or business rule error
                _logger.LogWarning(argEx, "Validation failed for Create user | UserId: {UserId}", request.Id);
                return BadRequest(new ProblemDetails
                {
                    Title = "Validation Error",
                    Detail = argEx.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating user | UserId: {UserId}", request.Id);
                return StatusCode(500, new ProblemDetails
                {
                    Title = "Internal Server Error",
                    Detail = ex.Message
                });
            }
        }

        /// <summary>
        /// Update an existing user
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(string Id , [FromBody] UserRequest request)
        {
            if (Id != request.Id)
                return BadRequest("ID in URL does not match ID in request body.");


            if (string.IsNullOrWhiteSpace(request.Id))
            {
                return BadRequest(new ProblemDetails
                {
                    Title = "Invalid ID",
                    Detail = "User ID cannot be null or empty."
                });
            }

            try
            {
                var updated = await _userService.UpdateUserAsync(Id,request);

                if (!updated)
                    return NotFound(new ProblemDetails
                    {
                        Title = "User Not Found",
                        Detail = $"No user found with ID {Id}."
                    });

                return Ok(new
                {
                    Message = $"User with ID {Id} was Update successfully."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating user | ID: {UserId}", Id);
                return StatusCode(500, new ProblemDetails
                {
                    Title = "Internal Server Error",
                    Detail = ex.Message
                });
            }
        }


        /// <summary>
        /// Delete a user by ID
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(string id)
        {
            try
            {
                _logger.LogInformation("API Call: Delete user | ID: {UserId}", id);

                var deleted = await _userService.DeleteUserAsync(id);

                if (!deleted)
                {
                    _logger.LogWarning("User not found for deletion | ID: {UserId}", id);
                    return NotFound(new ProblemDetails
                    {
                        Title = "User Not Found",
                        Detail = $"No user found with ID {id}."
                    });
                }

                _logger.LogInformation("User deleted successfully | ID: {UserId}", id);
                return Ok(new
                {
                    Message = $"User with ID {id} was Deleted successfully."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting user | ID: {UserId}", id);
                return StatusCode(500, new ProblemDetails
                {
                    Title = "Internal Server Error",
                    Detail = ex.Message
                });
            }
        }


    }
}