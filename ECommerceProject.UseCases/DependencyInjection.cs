
using ECommerceProject.Application.Contracts;
using ECommerceProject.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace ECommerceProject.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication (this IServiceCollection services)
        {
            services.AddAutoMapper(c => { }, typeof(DependencyInjection).Assembly);
            services.AddScoped<IProductService, ProductServices>();
           
            return services;
        }
    }
}
