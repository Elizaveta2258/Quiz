using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;

namespace Web.Auth
{
    public class CustomAuthenticationStateProvider : AuthenticationStateProvider
    {
        private readonly ProtectedSessionStorage _sessionStorage;
        private ClaimsPrincipal _anonymous = new ClaimsPrincipal(new ClaimsIdentity());

        public CustomAuthenticationStateProvider(ProtectedSessionStorage sessionStorage)
        {
            _sessionStorage = sessionStorage;
        }

        public override async Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            try
            {
                var result = await _sessionStorage.GetAsync<UserSession>("UserSession");
                if (result.Success && result.Value != null)
                {
                    var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.Name, result.Value.Name),
                        new Claim(ClaimTypes.Role, result.Value.Role),
                        new Claim("Id", result.Value.Id.ToString())
                    };
                    var identity = new ClaimsIdentity(claims, "CustomAuth");
                    return new AuthenticationState(new ClaimsPrincipal(identity));
                }
            }
            catch
            {
                // Ignored
            }

            return new AuthenticationState(_anonymous);
        }

        public async Task UpdateAuthenticationState(UserSession? userSession)
        {
            if (userSession != null)
            {
                await _sessionStorage.SetAsync("UserSession", userSession);
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, userSession.Name),
                    new Claim(ClaimTypes.Role, userSession.Role),
                    new Claim("Id", userSession.Id.ToString())
                };
                var identity = new ClaimsIdentity(claims, "CustomAuth");
                NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(new ClaimsPrincipal(identity))));
            }
            else
            {
                await _sessionStorage.DeleteAsync("UserSession");
                NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(_anonymous)));
            }
        }
    }
}
