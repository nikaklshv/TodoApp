using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace TodoApp.Controllers
{
    [Authorize]
    public class ProfileController : Controller
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;

        public ProfileController(UserManager<IdentityUser> userManager, SignInManager<IdentityUser> signInManager)
        {
            _userManager = userManager;
            _signInManager = signInManager;
        }

        public async Task<IActionResult> Index()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();
            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateInfo(string userName, string email, string? phoneNumber)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            if (!string.IsNullOrWhiteSpace(userName) && userName != user.UserName)
            {
                var setUserName = await _userManager.SetUserNameAsync(user, userName.Trim());
                if (!setUserName.Succeeded)
                {
                    TempData["ProfileError"] = string.Join(" ", setUserName.Errors.Select(e => e.Description));
                    return RedirectToAction(nameof(Index));
                }
            }

            if (!string.IsNullOrWhiteSpace(email) && email != user.Email)
            {
                var setEmail = await _userManager.SetEmailAsync(user, email.Trim());
                if (!setEmail.Succeeded)
                {
                    TempData["ProfileError"] = string.Join(" ", setEmail.Errors.Select(e => e.Description));
                    return RedirectToAction(nameof(Index));
                }
            }

            await _userManager.SetPhoneNumberAsync(user, phoneNumber?.Trim());
            await _signInManager.RefreshSignInAsync(user);

            TempData["ProfileSuccess"] = "Дані профілю оновлено.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(string currentPassword, string newPassword, string confirmPassword)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            if (newPassword != confirmPassword)
            {
                TempData["ProfileError"] = "Новий пароль та підтвердження не співпадають.";
                return RedirectToAction(nameof(Index));
            }

            var result = await _userManager.ChangePasswordAsync(user, currentPassword, newPassword);
            if (!result.Succeeded)
            {
                TempData["ProfileError"] = string.Join(" ", result.Errors.Select(e => e.Description));
                return RedirectToAction(nameof(Index));
            }

            await _signInManager.RefreshSignInAsync(user);
            TempData["ProfileSuccess"] = "Пароль успішно змінено.";
            return RedirectToAction(nameof(Index));
        }
    }
}