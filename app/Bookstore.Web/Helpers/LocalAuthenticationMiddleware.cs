using System;
using System.Security.Claims;
using System.Threading.Tasks;
using System.Web;
using Bookstore.Domain.Customers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Owin;
using Microsoft.Owin;
using HttpContext = System.Web.HttpContext;
using AspNetCoreHttpContext = Microsoft.AspNetCore.Http.HttpContext;
using AspNetCoreCookieOptions = Microsoft.AspNetCore.Http.CookieOptions;

namespace Bookstore.Web.Helpers
{
    public class LocalAuthenticationMiddleware
    {
        private const string UserId = "FB6135C7-1464-4A72-B74E-4B63D343DD09";

        private readonly RequestDelegate _next;
        private readonly ICustomerService _customerService;

        public LocalAuthenticationMiddleware(RequestDelegate next, ICustomerService customerService)
        {
            _next = next;
            _customerService = customerService;
        }

        public async Task InvokeAsync(AspNetCoreHttpContext httpContext)
        {
            if (httpContext.Request.Path.StartsWithSegments("/Authentication/Login"))
            {
                CreateClaimsPrincipal(httpContext);

                await SaveCustomerDetailsAsync();

                var userCookie = new HttpCookie("LocalAuthentication") { Expires = DateTime.Now.AddDays(1) };

                HttpContext.Current.Response.Cookies.Add(userCookie);

                httpContext.Response.Redirect("/");
                return;
            }
            else if (HttpContext.Current.Request.Cookies["LocalAuthentication"] != null)
            {
                CreateClaimsPrincipal(httpContext);

                await SaveCustomerDetailsAsync();

                await _next(httpContext);
            }
            else
            {
                await _next(httpContext);
            }
        }

        private void CreateClaimsPrincipal(AspNetCoreHttpContext httpContext)
        {
            var identity = new ClaimsIdentity("Application");

            identity.AddClaim(new Claim(ClaimTypes.Name, "bookstoreuser"));
            identity.AddClaim(new Claim("nameidentifier", UserId));
            identity.AddClaim(new Claim("given_name", "Bookstore"));
            identity.AddClaim(new Claim("family_name", "User"));
            identity.AddClaim(new Claim(ClaimTypes.Role, "Administrators"));

            httpContext.User = new ClaimsPrincipal(identity);
        }

        private async Task SaveCustomerDetailsAsync()
        {
            var identity = (ClaimsIdentity)HttpContext.Current.User.Identity;

            var dto = new CreateOrUpdateCustomerDto(
                identity.FindFirst("nameidentifier").Value,
                identity.Name,
                identity.FindFirst("given_name").Value,
                identity.FindFirst("family_name").Value);

            await _customerService.CreateOrUpdateCustomerAsync(dto);
        }
    }
}