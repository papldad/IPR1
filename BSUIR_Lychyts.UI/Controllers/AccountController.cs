using BSUIR_Lychyts.UI.Models;
using BSUIR_Lychyts.UI.Services.Authentication;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Mvc;
using BSUIR_Lychyts.UI.HelperClasses;          
using Microsoft.Extensions.Options;

namespace BSUIR_Lychyts.UI.Controllers
{
    public class AccountController : Controller
    {
        private readonly KeycloakData _keycloak;

        public AccountController(IOptions<KeycloakData> options)
        {
            _keycloak = options.Value;
        }
        public IActionResult Register()
        {
            return View(new RegisterUserViewModel());
        }

        [HttpPost]
        [AutoValidateAntiforgeryToken]
        public async Task<IActionResult> Register(RegisterUserViewModel user, [FromServices] IAuthService authService)
        {
            if (ModelState.IsValid)
            {
                if (user == null) return BadRequest();

                var result = await authService.RegisterUserAsync(user.Email, user.Password, user.Avatar);
                if (result.Result)
                {
                    return Redirect(Url.Action("Index", "Home"));
                }
                ModelState.AddModelError(string.Empty, result.ErrorMessage);
                return View(user);
            }
            return View(user);
        }

        public async Task Login()
        {
            await HttpContext.ChallengeAsync(
                OpenIdConnectDefaults.AuthenticationScheme,
                new AuthenticationProperties { RedirectUri = Url.Action("Index", "Home") });
        }

        [HttpPost]
        public async Task<IActionResult> Logout()
        {
            var idToken = await HttpContext.GetTokenAsync("id_token");

            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

            var logoutUrl = $"{_keycloak.Host}/realms/{_keycloak.Realm}/protocol/openid-connect/logout";
            if (!string.IsNullOrEmpty(idToken))
            {
                logoutUrl += $"?id_token_hint={Uri.EscapeDataString(idToken)}" +
                             $"&post_logout_redirect_uri={Uri.EscapeDataString("https://localhost:7001/")}";
            }

            return Redirect(logoutUrl);
        }
    }
}