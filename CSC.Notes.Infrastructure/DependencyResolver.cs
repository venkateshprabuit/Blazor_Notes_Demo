using CSC.Notes.Application.Interfaces;
using CSC.Notes.Infrastructure.Database;
using CSC.Notes.Infrastructure.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CSC.Notes.Infrastructure
{
    public static class DependencyResolver
    {
        public static async Task<IServiceCollection> AddInfrastructureAsync(this IServiceCollection services, IConfiguration configuration)
        {
            // initialize database            
            var connectionString = configuration.GetConnectionString("NoteConnection");
            services.AddDbContext<NoteContext>(options =>
            {
                options.UseSqlServer(connectionString, x => x.MigrationsAssembly(typeof(DependencyResolver).Assembly.GetName().Name));
            });

            await services.EnableMigrationAsync();

            services.RegisterRepositories();

            return services;
        }

        private static IServiceCollection RegisterRepositories(this IServiceCollection services)
        {
            services.AddScoped<INoteRepository, NoteRepository>();

            return services;
        }

        public static async Task EnableMigrationAsync(this IServiceCollection services)
        {
            using var context = services.BuildServiceProvider().GetRequiredService<NoteContext>();
            await context.Database.MigrateAsync();
        }

    }
}
