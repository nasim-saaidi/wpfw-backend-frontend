using Microsoft.AspNetCore.Antiforgery;

namespace functions.UserManager.Security;

public static class SecurityHandler
{
    public static IResult SecurityHandle(
        IAntiforgery antiforgery,
        HttpContext context)
    {
        var tokens = antiforgery.GetAndStoreTokens(context);
        return TypedResults.Ok(new { token = tokens.RequestToken });
    }
}