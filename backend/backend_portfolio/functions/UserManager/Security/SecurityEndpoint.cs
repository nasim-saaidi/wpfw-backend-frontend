using Microsoft.AspNetCore.Routing;

namespace functions.UserManager.Security;

public static class SecurityEndpoint
{
    public static RouteHandlerBuilder MapSecurityEndpoint(
        this RouteGroupBuilder routeGroupBuilder)
    {
        return routeGroupBuilder.MapGet("/csrf", 
        SecurityHandler.SecurityHandle);

        
    }
}


