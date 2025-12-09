
using Domain.Entities;
using Identity;
using Infra.Data;
using Infrastructure.Data.Seeding;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace API
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Configuração da base de dados
            builder.Services.AddDbContext<MyMEDIADbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            // Identity + JWT
            builder.Services.AddMyMEDIAIdentity(builder.Configuration);

            // Repositórios
            builder.Services.AddScoped<Infrastructure.Repositories.IProdutoRepository, Infrastructure.Repositories.ProdutoRepository>();

            // Controllers
            builder.Services.AddControllers();

            // Swagger
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new() { Title = "MyMEDIA API", Version = "v1" });

                c.AddSecurityDefinition("Bearer", new Microsoft.OpenApi.Models.OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = Microsoft.OpenApi.Models.SecuritySchemeType.Http,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = Microsoft.OpenApi.Models.ParameterLocation.Header,
                    Description = "Insira o token JWT assim: Bearer {seu token}"
                });

                c.AddSecurityRequirement(new Microsoft.OpenApi.Models.OpenApiSecurityRequirement
    {
        {
            new Microsoft.OpenApi.Models.OpenApiSecurityScheme
            {
                Reference = new Microsoft.OpenApi.Models.OpenApiReference
                {
                    Type = Microsoft.OpenApi.Models.ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
            });

            var app = builder.Build();

            // Swagger
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            // Middleware
            app.UseHttpsRedirection();
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();

            // Seed roles e admin
            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                Task.Run(async () =>
                {
                    await IdentityExtensions.SeedRolesAndAdmin(services);
                    var context = services.GetRequiredService<MyMEDIADbContext>();
                    await DbSeeder.Seed(context, services.GetRequiredService<UserManager<Utilizador>>());
                }).Wait();
            }
            app.Run();

        }
    }
}
