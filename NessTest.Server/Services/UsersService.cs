using AutoMapper;
using Azure.Core;
using DataAccess;
using Entities.Dbo;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using Models;
using NessTest.Server.Models;
using NessTest.Server.Services.Interfaces;
using NHibernate;
using System;
using System.Collections.Generic;
using System.Linq;
using BCrypt.Net;
using Microsoft.AspNetCore.Mvc.ViewFeatures;


public class UsersService : IUsersService
{
    private readonly ISessionFactoryHelper _sessionFactory;
    private readonly IMapper _mapper;
    private readonly ILogger<UsersService> _logger;
    private readonly IRolesService _rolesService;

    public UsersService(ISessionFactoryHelper sessionFactory, IMapper mapper, ILogger<UsersService> logger , IRolesService rolesService)
    {
        _sessionFactory = sessionFactory ?? throw new ArgumentNullException(nameof(sessionFactory));
        _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _rolesService = rolesService ??  throw new ArgumentNullException(nameof(rolesService));
    }

    public IList<UserItem> GetAllUsers()
    {
        try
        {
            _logger.LogInformation("Fetching all users from database...");

            using var session = _sessionFactory.GetSession();
            var users = session.Query<Entities.Dbo.Users>().ToList();

            _logger.LogInformation("Successfully retrieved {Count} users.", users.Count);

            var result = _mapper.Map<IList<UserItem>>(users);
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while fetching all users.");
            throw; //  CustomException 
        }
    }

    public UserItem GetUserById(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            _logger.LogWarning("GetUserById called with null or empty id.");
            return null;
        }

        try
        {
            _logger.LogInformation("Fetching user with ID {UserId}...", id);

            using var session = _sessionFactory.GetSession();
            var userEntity = session.Get<Entities.Dbo.Users>(id);

            if (userEntity == null)
            {
                _logger.LogWarning("User with ID {UserId} not found.", id);
                return null;
            }

            var result = _mapper.Map<UserItem>(userEntity);
            _logger.LogInformation("Successfully retrieved user with ID {UserId}.", id);
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while fetching user with ID {UserId}.", id);
            throw;
        }
    }

    public IList<UserItem> SearchUsers(string? username , string? role)
    {
        try
        {
            _logger.LogInformation(
                "Searching users | Role: {Role}, Username: {Username}",
                role, username);

            using var session = _sessionFactory.GetSession();

            IQueryable<Entities.Dbo.Users> query =
                session.Query<Entities.Dbo.Users>();

            if (!string.IsNullOrWhiteSpace(role))
            {
                query = query.Where(u => u.Role.Description.Contains(role));
            }

            if (!string.IsNullOrWhiteSpace(username))
            {
                query = query.Where(u => u.Username.Contains(username));
            }

            var users = query
                .OrderBy(u => u.Username)
                .ToList();

            _logger.LogInformation("Search returned {Count} users", users.Count);

            return _mapper.Map<IList<UserItem>>(users);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while searching users.");
            throw;
        }
    }
    public async Task<UserItem> CreateUserAsync(UserRequest request)
    {
        if (request == null)
            throw new ArgumentNullException(nameof(request));

        try
        {
            using var session = _sessionFactory.GetSession();
            using var transaction = session.BeginTransaction();

            var existingUser = session.Query<Entities.Dbo.Users>()
                                      .FirstOrDefault(u => u.Id == request.Id);
            if (existingUser != null)
            {
                throw new ArgumentException($"User with ID '{request.Id}' already exists.");
            }

            // Map DTO to entity
            var userEntity = _mapper.Map<Entities.Dbo.Users>(request);

            //var tempPassword = "Test123!"; 
            //var salt = BCrypt.Net.BCrypt.GenerateSalt();
            //userEntity.Password = BCrypt.Net.BCrypt.HashPassword(tempPassword, salt);
            //userEntity.Salt = salt;
            userEntity.Password = "TEMP_PASSWORD";  
            userEntity.Salt = "TEMP_SALT";
            userEntity.IsTemporaryPassword = true;
            userEntity.CreateDate = DateTime.UtcNow;
            userEntity.LastUpdateDate = DateTime.UtcNow;
            userEntity.Managerid = "1";

            var roleEntity = session.Get<Entities.Lookup.Role>(request.RoleId);
            userEntity.Role = roleEntity;

            var DEFAULT_ORG_LEVEL_ID = 1; //swich to get data from appSettings
            userEntity.Organizationlevels =
            session.Get<Organizationlevels>(DEFAULT_ORG_LEVEL_ID)
            ?? throw new Exception("Default OrganizationLevel not found");              

            await session.SaveAsync(userEntity);
            await transaction.CommitAsync();

            _logger.LogInformation("User created successfully | ID: {UserId}", userEntity.Id);

            // Map entity back to DTO
            return _mapper.Map<UserItem>(userEntity);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while creating user | UserId: {UserId}", request.Id);
            throw;
        }
    }

    public async Task<bool> UpdateUserAsync(string Id ,UserRequest request)
    {
        if (string.IsNullOrWhiteSpace(Id))
            throw new ArgumentNullException(nameof(Id));
        if (request == null)
            throw new ArgumentNullException(nameof(request));

        try
        {
            using var session = _sessionFactory.GetSession();
            using var transaction = session.BeginTransaction();

            var userEntity = await session.GetAsync<Entities.Dbo.Users>(Id);
            if (userEntity == null)
            {
                _logger.LogWarning("User with ID {UserId} not found for update.", Id);
                return false;
            }

            _mapper.Map(request, userEntity);

            var roleEntity = session.Get<Entities.Lookup.Role>(request.RoleId);
            userEntity.Role = roleEntity;
            userEntity.LastUpdateDate = DateTime.UtcNow;

            await session.UpdateAsync(userEntity);
            await transaction.CommitAsync();

            _logger.LogInformation("User updated successfully | ID: {UserId}", Id);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating user | ID: {UserId}", Id);
            throw;
        }
    }

    public async Task<bool> DeleteUserAsync(string id)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new ArgumentNullException(nameof(id));

        try
        {
            using var session = _sessionFactory.GetSession();
            using var transaction = session.BeginTransaction();

            var userEntity = await session.GetAsync<Entities.Dbo.Users>(id);

            if (userEntity == null)
            {
                _logger.LogWarning("User with ID {UserId} not found for deletion.", id);
                return false;
            }

            await session.DeleteAsync(userEntity);
            await transaction.CommitAsync();

            _logger.LogInformation("User deleted successfully | ID: {UserId}", id);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error occurred while deleting user | ID: {UserId}", id);
            throw;
        }
    }
}

