using Company.MVC.DAL.Models;
using Company.MVC.PL.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using NuGet.Common;
using System.Threading.Tasks;

namespace Company.MVC.PL.Controllers
{

    public class AccountController : Controller
    {
        private readonly UserManager<AppUser> _user;
        private readonly SignInManager<AppUser> _signIn;

        public AccountController(UserManager<AppUser> user, SignInManager<AppUser> signIn)
        {
            _user = user;
            _signIn = signIn;
        }
        #region SignUp


        [HttpGet]
        public IActionResult SignUp()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> SignUp(SignUpDto model)
        {
            if (ModelState.IsValid)
            {
                if (await _user.FindByNameAsync(model.UserName) is null)
                {
                    if (await _user.FindByEmailAsync(model.Email) is null)
                    {
                        var user = new AppUser()
                        {
                            UserName = model.UserName,
                            FirstName = model.FirstName,
                            LastName = model.LastName,
                            Email = model.Email,
                            IsAgree = model.IsAgree
                        };
                        var result = await _user.CreateAsync(user, model.Password);
                        if (result.Succeeded)
                        {
                            return RedirectToAction("SignIn", "Account");
                        }
                        else
                        {
                            foreach (var item in result.Errors)
                            {
                                ModelState.AddModelError("", item.Description);
                            }
                        }
                    }
                }

            }


            return View(model);
        }

        #endregion

        #region SignIn

        [HttpGet]
        public IActionResult SignIn()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SignIn(SignInDto model)
        {
            if (ModelState.IsValid)
            {
                var user = await _user.FindByEmailAsync(model.Email);
                if (user is not null)
                {
                    var flag = await _user.CheckPasswordAsync(user, model.Password);
                    if (flag)
                    {
                        var result = await _signIn.PasswordSignInAsync(user, model.Password, model.RememberMe, false);
                        if (result.Succeeded)
                        {
                            return RedirectToAction("Index", "Home");
                        }
                    }
                }
                ModelState.AddModelError("", "Invalid Email Or Password");

            }
            return View(model);
        }
        #endregion

        #region Forget Password
        [HttpGet]
        public IActionResult ForgetPassword()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> SendResetPasswordUrl(ForgetPasswordDto model)
        {
            if (ModelState.IsValid)
            {
                var user = await _user.FindByEmailAsync(model.Email);
                if (user is not null )
                {
                    var token =await _user.GeneratePasswordResetTokenAsync(user);
                    var url = Url.Action("ResetPassword", "Account", new { Email = model.Email, Token = token }, Request.Scheme);
                    var email = new Email()
                    {
                        To = model.Email,
                        Subject = "Reset Password",
                        Body = url
                    };
                    var flag = EmailSettings.SendEmail(email);
                    if (flag)
                    {
                       return RedirectToAction("CheeckInbox");
                    }
                }
            }

            ModelState.AddModelError("", "Invalid Reset Password");
            return View("ForgetPassword" , model);
        }
        [HttpGet]
        public IActionResult CheeckInbox ()
        {
            return View();
        }

        [HttpGet]
        public IActionResult ResetPassword(string email , string token)
        {
            TempData["Email"] = email ;
            TempData["Token"] = token;
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> ResetPassword(ResetPasswordDto model)
        {
            if(ModelState.IsValid)
            {
                var email = TempData["Email"] as string;
                var token = TempData["Token"] as string;

                if (email is null || token is null)
                    return BadRequest("Invalid Operation");
                var user = await _user.FindByEmailAsync(email);

                if (user is not null)
                {
                    var result = await _user.ResetPasswordAsync(user, token, model.Password);
                    if (result.Succeeded)
                    {
                        return RedirectToAction("SignIn");
                    }
                }
                ModelState.AddModelError("", "Invalid Reset Operation");
            }
            return View(model);
        }
        #endregion

    } 
}
