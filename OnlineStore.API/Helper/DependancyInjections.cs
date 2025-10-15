using Microsoft.EntityFrameworkCore;
using OnlineStore.Core.IServices;
using OnlineStore.Core;
using OnlineStore.Repository;
using OnlineStore.Repository.Data.Contexts;
using OnlineStore.Service.Services.Products;
using OnlineStore.Core.Mapping.Products;
using Microsoft.AspNetCore.Mvc;
using OnlineStore.API.Errors;
using StackExchange.Redis;
using OnlineStore.Service.Services.Basket;
using OnlineStore.Core.Mapping.Basket;
using OnlineStore.Core.IRepositories;
using OnlineStore.Repository.Repositories;
using OnlineStore.Service.Services.Cache;
using OnlineStore.Repository.Identity.Context;
using OnlineStore.Core.Entities.Identity;
using Microsoft.AspNetCore.Identity;
using OnlineStore.Service.Services.Tokens;
using OnlineStore.Service.Services.Users;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using OnlineStore.Core.Mapping.Orders;
using OnlineStore.Service.Services.Orders;

namespace OnlineStore.API.Helper
{
    public static class DependancyInjections
    {
        // calling Extenstion Methods
        public static IServiceCollection AddDependancyInjection(this IServiceCollection services,IConfiguration configuration) 
        {
            services.AddBuiltInServices();
            services.AddSwaggerServies();
            services.AddDbContextService(configuration);
            services.AddIdentityServices();
            services.AddRedisService(configuration);
            services.AddUserDefinedServices();
            services.AddAutoMapperService(configuration);
            services.AddConfigurationInvalidModelStateResponseService();
            services.AddAuthenticationService(configuration);

            return services;
        }

       
        
      
        // These are all Extenstion Methods 
        public static IServiceCollection AddBuiltInServices(this IServiceCollection services) 
        {
            services.AddControllers();
            return services;
        }

        public static IServiceCollection AddSwaggerServies(this IServiceCollection services) 
        {
          services.AddEndpointsApiExplorer();
          services.AddSwaggerGen();

            return services;
        }

        public static IServiceCollection AddDbContextService(this IServiceCollection services, IConfiguration configuration)
        {
             services.AddDbContext<StoreDbContext>(options =>
             {
                 options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"));
             });
             services.AddDbContext<StoreIdentityDbContext>(options =>
             {
                 options.UseSqlServer(configuration.GetConnectionString("IdentityDefaultConnection"));
             });
            return services;

        }

        public static IServiceCollection AddIdentityServices(this IServiceCollection services)
        {
            services.AddIdentity<ApplicationUser, IdentityRole>().AddEntityFrameworkStores<StoreIdentityDbContext>();
            return services;
        }

        public static IServiceCollection AddRedisService(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddSingleton<IConnectionMultiplexer>((serviceProvider) =>
            {
                var connection = configuration.GetConnectionString("Redis");
                return ConnectionMultiplexer.Connect(connection);
            });

            return services;

        }

        public static IServiceCollection AddUserDefinedServices(this IServiceCollection services)
        {
            services.AddScoped<IBasketService, BasketService>();
            services.AddScoped<ICacheService, CacheService>();
            services.AddScoped<IProductService, ProductService>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<ITokenService, TokenService>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IOrderService, OrderService>();
            return services;

        }
       
        public static IServiceCollection AddAutoMapperService(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddAutoMapper(m => m.AddProfile(new ProductProfile(configuration)));
            services.AddAutoMapper(m => m.AddProfile(new BasketProfile()));
            services.AddAutoMapper(m => m.AddProfile(new OrderProfile(configuration)));

            return services;

        }
       
        public static IServiceCollection AddConfigurationInvalidModelStateResponseService(this IServiceCollection services)
        {
            services.Configure<ApiBehaviorOptions>(options =>
            {
                options.InvalidModelStateResponseFactory = (actionContext) =>
                {
                    var errors = actionContext.ModelState.Where(p => p.Value.Errors.Count() > 0)
                                                         .SelectMany(p => p.Value.Errors)
                                                         .Select(p => p.ErrorMessage);
                    var response = new APIValidationErrorResponse()
                    {
                        Errors = errors
                    };
                    return new BadRequestObjectResult(response);
                };
            });

            return services;

        }
        
        public static IServiceCollection AddAuthenticationService(this IServiceCollection services, IConfiguration configuration)
        {

            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            }).AddJwtBearer(options =>{
                options.TokenValidationParameters = new TokenValidationParameters()
                {
                    ValidateIssuer = true,
                    ValidIssuer = configuration["JWT:Issuer"],
                    ValidateAudience= true,
                    ValidAudience = configuration["JWT:Audience"],
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(configuration["JWT:Key"]))
                };
            });
            return services;

        }
    }
}
