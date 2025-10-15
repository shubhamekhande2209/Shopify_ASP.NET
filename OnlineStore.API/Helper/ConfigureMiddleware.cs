using OnlineStore.API.Middlewares;
using OnlineStore.Repository.Data.Contexts;
using OnlineStore.Repository.Data;
using Microsoft.EntityFrameworkCore;
using OnlineStore.Repository.Identity.Context;
using Microsoft.AspNetCore.Identity;
using OnlineStore.Core.Entities.Identity;
using OnlineStore.Repository.Identity;

namespace OnlineStore.API.Helper
{
    public static class ConfigureMiddleware
    {
        public static async Task<WebApplication> ConfigureMiddlewaresAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var services = scope.ServiceProvider;
            var context = services.GetRequiredService<StoreDbContext>();
            var identityContext = services.GetRequiredService<StoreIdentityDbContext>();
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
            var loggerFactory = services.GetRequiredService<ILoggerFactory>();
            try
            {
                await context.Database.MigrateAsync();
                await StoreDbContextSeed.Seed(context);
                await identityContext.Database.MigrateAsync();
                await StoreIdentityDbContextSeed.SeedAppicationUserAsyc(userManager);

            }
            catch (Exception ex)
            {
                var logger = loggerFactory.CreateLogger<Program>();
                logger.LogError(ex, "There is a Problem While Applying the Migration!");

            }

            app.UseMiddleware<ExceptionMiddleware>();
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }
            app.UseStatusCodePagesWithRedirects("/error/{0}");
            app.UseStaticFiles();
            app.UseHttpsRedirection();
            app.UseAuthentication();
            app.UseAuthorization();

            app.MapControllers();
            return app;
        }

        
    }
}
