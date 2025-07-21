using Application.Service.Identity;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DI
{
    public static class ServiceContainer
    {
        public static IServiceCollection AddApplicationService(this IServiceCollection serivce)
        {
            serivce.AddScoped<IAccountService, AccountService>();
            return serivce;
        }
    }
}
