using System;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace MyProject01.Web.Startup
{
    public static class AuthConfigurer
    {
        public static void Configure(IServiceCollection services, IConfiguration configuration)
        {
            services.ConfigureApplicationCookie(o => { o.AccessDeniedPath = "/Account/Forbidden"; });

            // Lấy bool có mặc định, không Parse thẳng chuỗi
            var jwtEnabled = configuration.GetValue("Authentication:JwtBearer:IsEnabled", false);
            if (!jwtEnabled) return; // MVC tier không cần JWT thì để false

            var issuer = configuration["Authentication:JwtBearer:Issuer"];
            var audience = configuration["Authentication:JwtBearer:Audience"];
            var securityKey = configuration["Authentication:JwtBearer:SecurityKey"];

            if (string.IsNullOrWhiteSpace(issuer) ||
                string.IsNullOrWhiteSpace(audience) ||
                string.IsNullOrWhiteSpace(securityKey))
            {
                throw new InvalidOperationException(
                    "Missing JWT config: Issuer/Audience/SecurityKey in appsettings."
                );
            }

            services.AddAuthentication()
                .AddJwtBearer(options =>
                {
                    options.Audience = audience;
                    options.TokenValidationParameters = new TokenValidationParameters
                    {
                        ValidateIssuerSigningKey = true,
                        IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(securityKey)),
                        ValidateIssuer = true,
                        ValidIssuer = issuer,
                        ValidateAudience = true,
                        ValidAudience = audience,
                        ValidateLifetime = true,
                        ClockSkew = TimeSpan.Zero
                    };
                });
        }
    }
}
