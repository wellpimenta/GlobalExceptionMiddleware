using GlobalExceptionMiddleware.Data;
using GlobalExceptionMiddleware.Middleware;
using GlobalExceptionMiddleware.Repository;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.OpenApi.Models;

namespace GlobalExceptionMiddleware
{
    public class Startup
    {
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        // Configura os serviços da aplicação
        public void ConfigureServices(IServiceCollection services)
        {
            // Adiciona o DbContext com InMemory Database
            services.AddDbContext<ContatoDbContext>(options =>
                options.UseInMemoryDatabase("ContatosDb"));

            // Registra o repositório
            services.AddScoped<IContatoRepository, ContatoRepository>();

            // Adiciona suporte a controllers
            services.AddControllers();

            // Adiciona suporte ao Swagger
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "GlobalExceptionMiddleware API", Version = "v1" });
            });
        }

        // Configura o pipeline de requisições HTTP
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {
            // Middleware de tratamento global de exceções
            app.UseMiddleware<GlobalExceptionHandleMiddleware>();

            if (env.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "GlobalExceptionMiddleware API v1");
                });
            }

            app.UseHttpsRedirection();

            app.UseRouting();

            app.UseAuthorization();

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
            });
        }
    }
}