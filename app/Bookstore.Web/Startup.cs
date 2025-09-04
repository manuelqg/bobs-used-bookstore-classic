using Microsoft.AspNetCore.Owin;
using Microsoft.Owin;
using Microsoft.Owin.Security.OpenIdConnect;
using Owin;
using Autofac;
using NLog;
using System;
using System.IO;

[assembly: OwinStartup(typeof(Bookstore.Web.Startup))]

namespace Bookstore.Web
{
    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            // Configure logging
            ConfigureLogging();

            // Configure application settings
            ConfigureAppSettings();

            // Configure dependency injection
            ConfigureDependencyInjection(app);

            // Configure authentication
            ConfigureAuthentication(app);
        }

        private void ConfigureLogging()
        {
            try
            {
                // Configure NLog
                var config = new NLog.Config.LoggingConfiguration();

                // Add console target for local debugging
                var consoleTarget = new NLog.Targets.ConsoleTarget("console");

                // Set rules for mapping loggers to targets
                config.AddRule(LogLevel.Debug, LogLevel.Fatal, consoleTarget);

                // Apply configuration
                LogManager.Configuration = config;

                // Log startup message
                LogManager.GetCurrentClassLogger().Info("Logging initialized");
            }
            catch (Exception ex)
            {
                // Fallback to console if NLog configuration fails
                Console.WriteLine($"Error configuring logging: {ex.Message}");
            }
        }

        private void ConfigureAppSettings()
        {
            try
            {
                // Load application settings
                // Note: In a real application, you would load configuration from appsettings.json
                // or other configuration sources
                Console.WriteLine("Application settings configured");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error configuring application settings: {ex.Message}");
                throw;
            }
        }

        private void ConfigureDependencyInjection(IAppBuilder app)
        {
            try
            {
                // Create and build Autofac container
                var builder = new ContainerBuilder();

                // Register dependencies
                RegisterServices(builder);

                // Build the container
                var container = builder.Build();

                // Use Autofac as the dependency resolver
                app.UseAutofacMiddleware(container);

                Console.WriteLine("Dependency injection configured");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error configuring dependency injection: {ex.Message}");
                throw;
            }
        }

        private void RegisterServices(ContainerBuilder builder)
        {
            // Register your services here
            // Example:
            // builder.RegisterType<BookService>().As<IBookService>().InstancePerRequest();
        }

        private void ConfigureAuthentication(IAppBuilder app)
        {
            try
            {
                // Configure OpenID Connect authentication
                app.UseOpenIdConnectAuthentication(new OpenIdConnectAuthenticationOptions
                {
                    ClientId = "default-client-id",
                    Authority = "https://login.microsoftonline.com/common",
                    RedirectUri = "https://localhost:44321/signin-oidc",
                    PostLogoutRedirectUri = "https://localhost:44321/",
                    Scope = "openid profile email",
                    ResponseType = "code id_token",
                    Notifications = new OpenIdConnectAuthenticationNotifications
                    {
                        AuthenticationFailed = context =>
                        {
                            context.HandleResponse();
                            context.Response.Redirect("/Home/Error?message=" + context.Exception.Message);
                            return System.Threading.Tasks.Task.FromResult(0);
                        }
                    }
                });

                Console.WriteLine("Authentication configured");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error configuring authentication: {ex.Message}");
                throw;
            }
        }
    }
}