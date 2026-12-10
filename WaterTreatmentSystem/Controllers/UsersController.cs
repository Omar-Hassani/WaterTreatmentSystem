using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WaterTreatmentSystem.Authorization;
using WaterTreatmentSystem.Models;

namespace WaterTreatmentSystem.Controllers
{
    /// <summary>إدارة حسابات المستخدمين — للمدير فقط. التسجيل العام مغلق.</summary>
    [Authorize(Policy = AppPolicies.ManageUsers)]
    public class UsersController : AppController
    {
        private readonly UserManager<IdentityUser> _userManager;

        public UsersController(UserManager<IdentityUser> userManager) => _userManager = userManager;

        public async Task<IActionResult> Index()
        {
            var currentId = _userManager.GetUserId(User);
            var users = await _userManager.Users.AsNoTracking().OrderBy(u => u.Email).ToListAsync();
            var list = new List<UserListItem>(users.Count);

            foreach (var u in users)
            {
                var roles = await _userManager.GetRolesAsync(u);
                list.Add(new UserListItem
                {
                    Id = u.Id,
                    Email = u.Email ?? u.UserName ?? "",
                    Role = roles.FirstOrDefault(),
                    IsLockedOut = u.LockoutEnd.HasValue && u.LockoutEnd > DateTimeOffset.UtcNow,
                    IsCurrentUser = u.Id == currentId
                });
            }

            return View(list);
        }

        public IActionResult Create() => View(new CreateUserViewModel());

        [HttpPost]
        public async Task<IActionResult> Create(CreateUserViewModel model)
        {
            if (!AppRoles.All.Contains(model.Role))
                ModelState.AddModelError(nameof(model.Role), "الدور غير صالح");

            if (!ModelState.IsValid) return View(model);

            var email = model.Email.Trim();
            var user = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
            {
                foreach (var e in result.Errors) ModelState.AddModelError(string.Empty, e.Description);
                model.Password = string.Empty;
                return View(model);
            }

            await _userManager.AddToRoleAsync(user, model.Role);
            FlashSuccess($"تم إنشاء حساب {email} بصلاحية «{AppRoles.DisplayName(model.Role)}».");
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> ChangeRole(string id, string role)
        {
            if (!AppRoles.All.Contains(role)) return BadRequest();

            var user = await FindOtherUserAsync(id);
            if (user == null) return RedirectToAction(nameof(Index));

            var current = await _userManager.GetRolesAsync(user);
            await _userManager.RemoveFromRolesAsync(user, current);
            await _userManager.AddToRoleAsync(user, role);
            await _userManager.UpdateSecurityStampAsync(user); // يجبر إعادة تحميل الصلاحيات

            FlashSuccess($"تم تغيير صلاحية {user.Email} إلى «{AppRoles.DisplayName(role)}».");
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> ToggleLock(string id)
        {
            var user = await FindOtherUserAsync(id);
            if (user == null) return RedirectToAction(nameof(Index));

            var locked = user.LockoutEnd.HasValue && user.LockoutEnd > DateTimeOffset.UtcNow;
            if (locked)
            {
                await _userManager.SetLockoutEndDateAsync(user, null);
                await _userManager.ResetAccessFailedCountAsync(user);
                FlashSuccess($"تم تفعيل حساب {user.Email}.");
            }
            else
            {
                await _userManager.SetLockoutEnabledAsync(user, true);
                await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.MaxValue);
                await _userManager.UpdateSecurityStampAsync(user); // طرد الجلسات المفتوحة
                FlashSuccess($"تم تعطيل حساب {user.Email}.");
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> ResetPassword(string id, string newPassword)
        {
            var user = await FindOtherUserAsync(id);
            if (user == null) return RedirectToAction(nameof(Index));

            if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length > 128)
            {
                FlashError("كلمة المرور الجديدة غير صالحة.");
                return RedirectToAction(nameof(Index));
            }

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var result = await _userManager.ResetPasswordAsync(user, token, newPassword);
            if (!result.Succeeded)
            {
                FlashError(string.Join(" ", result.Errors.Select(e => e.Description)));
                return RedirectToAction(nameof(Index));
            }

            await _userManager.UpdateSecurityStampAsync(user);
            FlashSuccess($"تم تعيين كلمة مرور جديدة لـ {user.Email}.");
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        public async Task<IActionResult> Delete(string id)
        {
            var user = await FindOtherUserAsync(id);
            if (user == null) return RedirectToAction(nameof(Index));

            await _userManager.DeleteAsync(user);
            FlashSuccess($"تم حذف حساب {user.Email}.");
            return RedirectToAction(nameof(Index));
        }

        /// <summary>يجلب المستخدم الهدف ويمنع المدير من تعديل أو حذف حسابه الشخصي (حتى لا يفقد النظام آخر مدير).</summary>
        private async Task<IdentityUser?> FindOtherUserAsync(string id)
        {
            if (id == _userManager.GetUserId(User))
            {
                FlashError("لا يمكنك تعديل صلاحية حسابك أو تعطيله أو حذفه.");
                return null;
            }

            var user = await _userManager.FindByIdAsync(id);
            if (user == null) FlashError("المستخدم غير موجود.");
            return user;
        }
    }
}
