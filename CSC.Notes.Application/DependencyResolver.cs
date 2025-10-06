using CSC.Notes.Application.Implementations;
using CSC.Notes.Application.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace CSC.Notes.Application
{
    public static class DependencyResolver
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<INoteServices, NoteServices>();

            return services;
        }
    }
}
