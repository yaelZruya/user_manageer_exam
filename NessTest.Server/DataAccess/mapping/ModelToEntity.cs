using AutoMapper;
using Entities.Dbo;
using Entities.Lookup;
using NessTest.Server.Models;
using System;

namespace Services.mapping
{
    public class ModelToEntity : Profile
    {
        public ModelToEntity()
        {
            CreateMap<UserRequest, Users>()
                .ForMember(dest => dest.Role, opt => opt.Ignore())
                .ForMember(dest => dest.Password, opt => opt.Ignore())
                .ForMember(dest => dest.Salt, opt => opt.Ignore())
                .ForMember(dest => dest.IsTemporaryPassword, opt => opt.Ignore())
                .ForMember(dest => dest.CreateDate, opt => opt.Ignore())
                .ForMember(dest => dest.LastUpdateDate, opt => opt.Ignore())
                .ForMember(dest => dest.Organizationlevels, opt => opt.Ignore())
                .ForMember(dest => dest.Managerid, opt => opt.Ignore());
        }
    }
}
