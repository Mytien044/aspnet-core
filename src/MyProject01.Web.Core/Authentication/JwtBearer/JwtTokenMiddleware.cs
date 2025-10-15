using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

public static class JwtTokenMiddlewareExtensions
{
    public static IApplicationBuilder UseJwtTokenMiddleware(
        this IApplicationBuilder app,
        string scheme = JwtBearerDefaults.AuthenticationScheme)
    {
        return app.Use(async (ctx, next) =>
        {
            if (ctx.User?.Identity?.IsAuthenticated != true)
            {
                var result = await ctx.AuthenticateAsync(scheme);
                if (result?.Succeeded == true && result.Principal != null)
                {
                    ctx.User = result.Principal;
                }
            }

            // luôn có next trong pipeline khi dùng app.Use(...),
            // nhưng phòng hờ:
            if (next != null) await next();
        });
    }
}
