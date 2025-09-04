
    using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.HttpsPolicy;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Routing;
using Microsoft.AspNetCore.Http;
using System.Data.Entity;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Mvc.NewtonsoftJson;

namespace Bookstore
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add configuration sources
            builder.Configuration.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
            builder.Configuration.AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true);
            builder.Configuration.AddEnvironmentVariables();

            // Store configuration in static ConfigurationManager
            ConfigurationManager.Configuration = builder.Configuration;

            // Add database connection string
            var connectionString = builder.Configuration.GetConnectionString("BookstoreDatabaseConnection");

            // Add services to the container (formerly ConfigureServices)
            builder.Services.AddControllersWithViews()
                .AddNewtonsoftJson(options =>
                {
                    options.SerializerSettings.ReferenceLoopHandling = ReferenceLoopHandling.Ignore;
                });

            // Register areas
            builder.Services.AddMvc()
                .AddMvcOptions(options =>
                {
                    // Configure global filters (equivalent to FilterConfig.RegisterGlobalFilters)
                });

            // Add client-side validation
            builder.Services.AddRazorPages()
                .AddViewOptions(options =>
                {
                    options.HtmlHelperOptions.ClientValidationEnabled =
                        bool.Parse(builder.Configuration["ClientValidationEnabled"] ?? "true");
                });

            // Add bundling services (equivalent to BundleConfig.RegisterBundles)
            // In .NET Core, we typically use other approaches like WebOptimizer or Bundler & Minifier

            // Add service configuration from appSettings
            var environment = builder.Configuration["Environment"] ?? "Development";
            var authService = builder.Configuration["Services/Authentication"] ?? "local";
            var dbService = builder.Configuration["Services/Database"] ?? "local";
            var fileService = builder.Configuration["Services/FileService"] ?? "local";
            var imageValidationService = builder.Configuration["Services/ImageValidationService"] ?? "local";
            var loggingService = builder.Configuration["Services/LoggingService"] ?? "local";

            //Added Services
                

                var app = builder.Build();

                // Configure the HTTP request pipeline (formerly Configure method)
                if (app.Environment.EnvironmentName == "Development" ||
                    app.Configuration["Environment"] == "Development")
                {
                    app.UseDeveloperExceptionPage();
                }
                else
                {
                    app.UseExceptionHandler("/Home/Error");
                    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
                    app.UseHsts();
                }

                app.UseHttpsRedirection();
                app.UseStaticFiles();

                //Added Middleware
                
                app.UseRouting();

                app.UseAuthorization();

                // Configure routes (equivalent to RouteConfig.RegisterRoutes)
                app.UseEndpoints(endpoints =>
                {
                    // Register area routes if needed
                    endpoints.MapControllerRoute(
                        name: "areas",
                        pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

                    endpoints.MapControllerRoute(
                        name: "default",
                        pattern: "{controller=Home}/{action=Index}/{id?}");
                });
                
                // Configure error handling and logging
                app.Use(async (context, next) =>
                {
                    try
                    {
                        await next();
                    }
                    catch (Exception ex)
                    {
                        var logger = context.RequestServices.GetRequiredService<ILogger<Program>>();
                        logger.LogError(ex, "An unhandled exception occurred");
                        throw;
                    }
                });

                app.Run();
            }
        }

        public class ConfigurationManager
        {
            public static IConfiguration Configuration { get; set; }
        }
    }