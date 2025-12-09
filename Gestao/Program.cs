
using Gestao.Data;
using Identity;
using Infra.Data;
using Microsoft.EntityFrameworkCore;

namespace Gestao
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // BD
            builder.Services.AddDbContext<MyMEDIADbContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            // Identity
            builder.Services.AddMyMEDIAIdentity(builder.Configuration);

            // Services
            builder.Services.AddScoped<GestaoService>();

            // Blazor Server
            builder.Services.AddRazorPages();
            builder.Services.AddServerSideBlazor();

            var app = builder.Build();

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapBlazorHub();
            app.MapFallbackToPage("/_Host");

            // Seed roles e admin
            using (var scope = app.Services.CreateScope())
            {
                var services = scope.ServiceProvider;
                IdentityExtensions.SeedRolesAndAdmin(services).Wait();
            }

            app.Run();
        }
    }
}
