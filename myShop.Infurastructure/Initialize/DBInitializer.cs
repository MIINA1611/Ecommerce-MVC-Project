using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using myShop.Domain.Models;
using myShop.Infurastructure.Data;

namespace myShop.Infurastructure.Initialize
{
    public class DBInitializer : IDBInitializer
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        public DBInitializer(AppDbContext context, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _context = context;
            _userManager = userManager;
            _roleManager = roleManager;
        }
        public async Task InitializeAsync()
        {
            try
            {
                if (_context.Database.GetPendingMigrations().Count() > 0)
                {
                    _context.Database.Migrate();
                }
            }
            catch (Exception)
            {
                throw;
            }

            if(!_roleManager.RoleExistsAsync(Helper.Admin).GetAwaiter().GetResult())
            {
                await _roleManager.CreateAsync(new IdentityRole(Helper.Admin));
                await _roleManager.CreateAsync(new IdentityRole(Helper.Customer));
                var password = "Admin123*";
                var email = "minaaymn3748@gmail.com";
                ApplicationUser user = new ApplicationUser()
                {
                    Id = Guid.NewGuid().ToString(),
                    UserName = email,
                    Email = email,
                    FirstName = "Mina",
                    LastName = "Ayman",
                    PhoneNumber = "01287002879",
                    Address = "AdminStreet",
                    City = "AdminCity",
                    EmailConfirmed=true
                };
                var result= await _userManager.CreateAsync(user,password);

                var userRes=_context.Users.FirstOrDefault(u => u.Email == email);

                await  _userManager.AddToRoleAsync(userRes, Helper.Admin);

            }
        }
    }
}
