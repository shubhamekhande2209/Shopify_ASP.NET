
using Microsoft.EntityFrameworkCore;
using OnlineStore.Core;
using OnlineStore.Core.IServices;
using OnlineStore.Repository;
using OnlineStore.Repository.Data;
using OnlineStore.Repository.Data.Contexts;
using OnlineStore.Service.Services.Products;
using AutoMapper;
using Microsoft.AspNetCore.Hosting;
using OnlineStore.Core.Mapping.Products;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http.HttpResults;
using OnlineStore.API.Errors;
using OnlineStore.API.Middlewares;
using OnlineStore.API.Helper;

namespace OnlineStore.API
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            builder.Services.AddDependancyInjection(builder.Configuration);
            var app = builder.Build();
            await app.ConfigureMiddlewaresAsync();
            app.Run();
        }
    }
}
