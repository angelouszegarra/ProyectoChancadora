using Chancadora.Application.Services;
using Chancadora.Infrastructure.Data.Scaffolded;
using Chancadora.Infrastructure.Repositories;
using Chancadora.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Chancadora.API.Config
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration config)
        {
            // Registrar DbContext
            services.AddDbContext<AppDbContext>(options =>
                options.UseMySql(
                    config.GetConnectionString("DefaultConnection"),
                    ServerVersion.AutoDetect(config.GetConnectionString("DefaultConnection"))
                )
            );

            // Repositorios
            services.AddScoped<IProductoRepository, ProductoRepository>();
            services.AddScoped<IVentaRepository, VentaRepository>();
            services.AddScoped<IClienteRepository, ClienteRepository>();
            services.AddScoped<IUsuarioRepository, UsuarioRepository>();
            services.AddScoped<IReciboRepository, ReciboRepository>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            return services;
        }

        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            // Servicios de Application
            services.AddScoped<ProductoService>();
            services.AddScoped<VentaService>();
            services.AddScoped<ClienteService>();
            services.AddScoped<UsuarioService>();
            services.AddScoped<ReciboService>();

            return services;
        }
    }
}