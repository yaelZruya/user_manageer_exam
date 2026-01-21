using AutoMapper;
using Entities.Dbo;
using Entities.Lookup;
using NessTest.Server.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Services.mapping
{
    public class EntityToModel  : Profile
    {
        public EntityToModel()
        {
           
            CreateMap<Entities.Lookup.Role, NessTest.Server.Models.RoleItem>();
  
            CreateMap<Users, UserItem>()
                .ForMember(dest => dest.OrganizationLevelName,
                           opt => opt.MapFrom(src => src.Organizationlevels != null ? src.Organizationlevels.Name : null))
                .ForMember(dest => dest.Role,
                           opt => opt.MapFrom(src => src.Role)); 
        }
    }
}
