namespace Kodeqa_Task.Helpers
{
    using Kodeqa_Task.DataAccess.DataContext;
    using Kodeqa_Task.DataAccess.Implementations;
    using Kodeqa_Task.DataAccess.Interfaces;
    using Kodeqa_Task.Services.Implementations;
    using Kodeqa_Task.Services.Interfaces;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.DependencyInjection;
    public static class DependencyInjectionHelper
    {
        public static void InjectDbContext(this IServiceCollection services, string connectionString)
        {
            services.AddDbContext<KodeqaTaskDbContext>(options => options.UseSqlServer(connectionString));
        }

        public static void InjectRepositories(this IServiceCollection services)
        {
            services.AddTransient<IProductRepository, ProductRepository>();
        }

        public static void InjectServices(this IServiceCollection services)
        {
            services.AddTransient<IProductService, ProductService>();
        }
    }
}