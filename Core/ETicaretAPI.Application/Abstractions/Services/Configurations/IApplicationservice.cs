using System;
using ETicaretAPI.Application.DTOs.Configuration;

namespace ETicaretAPI.Application.Abstractions.Services.Configurations;

public interface IApplicationservice
{
   List<Menu> GetAuthorizeDefinitionEndpoints(Type type);
}
