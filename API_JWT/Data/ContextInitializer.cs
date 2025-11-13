using API_JWT.Models;
using APIUtitlity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace API_JWT.Data
{
    public class ContextInitializer
    {
        public static async Task InitializeAsync(Context context, UserManager<AppUser> userManager)
        {
            if (context.Database.GetPendingMigrations().Count() > 0)
            {
                await context.Database.MigrateAsync();
            }

            if (!userManager.Users.Any()) 
            {
                var john = new AppUser
                {
                    Name= "JOHN", 
                    UserName="john",
                    Email="john@example.com",
                    EmailConfirmed=true,
                    LockoutEnabled=true,
                };
                await userManager.CreateAsync(john,SD.DefaultPassword);

                var peter = new AppUser
                {
                    Name = "PETER",
                    UserName = "peter",
                    Email = "peter@example.com",
                    EmailConfirmed = true,
                    LockoutEnabled = true,
                };
                await userManager.CreateAsync(peter, SD.DefaultPassword);

                var tom = new AppUser
                {
                    Name = "TOM",
                    UserName = "tom",
                    Email = "tom@example.com",
                    EmailConfirmed = true,
                    LockoutEnabled = true,
                };
                await userManager.CreateAsync(tom, SD.DefaultPassword);

                var barb = new AppUser
                {
                    Name = "BARB",
                    UserName = "barb",
                    Email = "barb@example.com",
                    EmailConfirmed = true,
                    LockoutEnabled = true,
                };
                await userManager.CreateAsync(barb, SD.DefaultPassword);


            }


        }
    }
}
