using NessTest.Server.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace NessTest.Server.Services.Interfaces
{
    public interface IUsersService
    {
        // Get all users
        IList<UserItem> GetAllUsers();

        // Get user by ID
        UserItem GetUserById(string id);

        // Search users by optional filters
        IList<UserItem> SearchUsers(string? usernam ,string? role);

        // Create a new user
        Task<UserItem> CreateUserAsync(UserRequest request);

        // Update an existing user
        Task<bool> UpdateUserAsync(string Id,UserRequest request);

        // Delete a user by ID
        Task<bool> DeleteUserAsync(string id);
    }
}
