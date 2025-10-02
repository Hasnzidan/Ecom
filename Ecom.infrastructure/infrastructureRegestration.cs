using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ecom.core.interfaces;
using Ecom.core.Services;
using Ecom.infrastructure.Repositries;
using Ecom.infrastructure.Repositries.Service;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;

namespace Ecom.infrastructure
{
    public static class infrastructureRegestration
    {
        public static IServiceCollection infrastructureConfiguration(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddScoped(typeof(IGenericRepositry<>), typeof(GenericRepository<>));
            services.AddSingleton<IFileProvider>(new PhysicalFileProvider(Path.Combine(Directory.GetCurrentDirectory(), "wwwroot")));
            services.AddSingleton<IImageManagementService, ImageManagementService>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddDbContext<Data.AppDbContext>(op =>
            {
                op.UseSqlServer( configuration.GetConnectionString("EcomDatabase"));
            });
            return services;
        }
    }
}
