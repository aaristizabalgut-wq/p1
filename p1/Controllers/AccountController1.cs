using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using project1MVC.Managers;
using project1MVC.Models;
using System.Security.Claims;

namespace project1MVC.Controllers
{
    [AllowAnonymous]
    public class AccountController(UserManager _userManager) : Controller
    {
        public IActionResult Login()
        {
            var viewModel = new LoginVM();
            return View(viewModel);
        }
        [HttpPost]
        public async Task<IActionResult> Login(LoginVM viewModel)
        {
            if (!ModelState.IsValid) return View(viewModel);

            var found = _userManager.Login(viewModel);
            if (found.UserId == 0)
            {
                ViewBag.message = "no matches found";
                return View();
            }
            // se redirige cuando el usuario es aceptado con sus credenciales 
            else
            {
                //guardar info del usuario
                List<Claim> claims = new List<Claim>()
                {
                    new Claim(ClaimTypes.NameIdentifier,found.UserId.ToString()),
                    new Claim(ClaimTypes.Name,found.FullName)
                };
                ClaimsIdentity claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                await HttpContext.SignInAsync(
                    CookieAuthenticationDefaults.AuthenticationScheme,
                    new ClaimsPrincipal(claimsIdentity),
                    new AuthenticationProperties() { AllowRefresh = true}
                    );

                return RedirectToAction("index", "Home");
            }
        }
        public IActionResult Register()
        {
            var viewNodel = new UserVM();
            return View();
        }

        [HttpPost]
        public IActionResult Register(UserVM viewModel)
        {
            if (!ModelState.IsValid) return View(viewModel);

            try
            {
                var response = _userManager.Register(viewModel);

                if (response != 0)
                {
                    ViewBag.message = "your account has been regisstered, please try logging in.";
                    ViewBag.Class = "alert-success";
                }
                else
                {
                    ViewBag.message = "Your account could not be registered";
                    ViewBag.Class = "alert-danger";
                }
            }
            catch (Exception ex)
            {
                ViewBag.message = ex.Message;
                ViewBag.Class = "alert-danger";
            }
                return View();
            }

        }
    }
