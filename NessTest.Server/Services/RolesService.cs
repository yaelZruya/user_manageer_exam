using AutoMapper;
using DataAccess;
using NessTest.Server.Models;
using NessTest.Server.Services.Interfaces;
using NHibernate;

namespace NessTest.Server.Services
{
    public class RolesService : IRolesService
    {
        private readonly ISessionFactoryHelper _sessionFactory;
        private readonly IMapper _mapper;
        private readonly ILogger<RolesService> _logger;

        public RolesService(ISessionFactoryHelper sessionFactory, IMapper mapper, ILogger<RolesService> logger)
        {
            _sessionFactory = sessionFactory ?? throw new ArgumentNullException(nameof(sessionFactory));
            _mapper = mapper ?? throw new ArgumentNullException(nameof(mapper));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }
        public IList<RoleItem> GetAllRoles()
        {
            try
            {
                _logger.LogInformation("Fetching all roles from DB");

                using var session = _sessionFactory.GetSession();
                var roles = session.Query<Entities.Lookup.Role>().ToList();

                _logger.LogInformation("Successfully retrieved {Count} roles.", roles.Count);

                var result = _mapper.Map<IList<RoleItem>>(roles);
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching all roles.");
                throw;
            }
        }

        public RoleItem GetRoleByCode(int code)
        {
            try
            {
                _logger.LogInformation("Fetching role with Code {Code} from DB", code);

                using var session = _sessionFactory.GetSession();
                var roleEntity = session.Query<Entities.Lookup.Role>()
                                        .FirstOrDefault(r => r.Code == code);

                if (roleEntity == null)
                {
                    _logger.LogWarning("Role with Code {Code} not found.", code);
                    return null; 
                }

                var roleItem = _mapper.Map<RoleItem>(roleEntity);

                _logger.LogInformation("Successfully retrieved role: {RoleDescription}", roleItem.Description);
                return roleItem;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while fetching role with Code {Code}", code);
                throw;
            }
        }


    }
}
