using FitnessAppIntership.Data;
using FitnessAppIntership.Data.Entities;
using FitnessAppIntership.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace FitnessAppIntership.Controllers
{
    [Authorize(Roles = "admin")]
    public class AccountController(ApplicationDbContext context, UserManager<AccountEntity> userManager) : Controller
    {
        public async Task<IActionResult> Index()
        {
            List<AccountEntity> accounts = context.Users.ToList();
            for (int i = accounts.Count - 1; i >= 0; i--)
            {
                if (await userManager.IsInRoleAsync(accounts[i], "admin"))
                    accounts.RemoveAt(i);
            }
            return View(accounts);
        }

        public IActionResult Register()
        {
            return LocalRedirect("/Identity/Account/Register");
        }

        public IActionResult Activate(string id)
        {
            AccountEntity? account = context.Users.Find(id);
            if (account != null)
            {
                account.Active = true;
                context.Entry(account).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        public IActionResult Deactivate(string id)
        {
            AccountEntity? account = context.Users.Find(id);
            if (account != null)
            {
                account.Active = false;
                context.Entry(account).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
                context.SaveChanges();
            }
            return RedirectToAction(nameof(Index));
        }

        public IActionResult ResetPassword(string id)
        {
            return View(new ResetPasswordViewModel { Id = id });
        }

        [HttpPost]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            string resetToken = await userManager.GeneratePasswordResetTokenAsync(context.Users.Find(model.Id));
            await userManager.ResetPasswordAsync(context.Users.Find(model.Id), resetToken, model.Password);
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(string id)
        {
            AccountEntity? entity = context.Users.Find(id);
            if (entity == null)
            {
                return NotFound();
            }
            return View(new AccountEditViewModel
            {
                Id = id,
                Email = entity.Email,
                PhoneNumber = entity.PhoneNumber,
                Username = entity.UserName
            });
        }

        [HttpPost]
        public async Task<IActionResult> Edit(AccountEditViewModel entity)
        {
            AccountEntity account = context.Users.Find(entity.Id);
            await userManager.SetUserNameAsync(account, entity.Username);
            await userManager.SetPhoneNumberAsync(account, entity.PhoneNumber);
            await userManager.SetEmailAsync(account, entity.Email);
            return RedirectToAction(nameof(Index));
        }
    }
}
