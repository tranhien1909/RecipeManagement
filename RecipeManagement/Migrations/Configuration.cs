using Microsoft.AspNet.Identity;
using Microsoft.AspNet.Identity.EntityFramework;
using RecipeManagement.Models;
using System.Collections.Generic;
using System.Data.Entity.Migrations;
using System.Linq;

namespace RecipeManagement.Migrations
{
    internal sealed class Configuration : DbMigrationsConfiguration<RecipeManagement.Models.RecipeContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }

        protected override void Seed(RecipeManagement.Models.RecipeContext context)
        {
            // Thêm dữ liệu mẫu cho Categories
            var categories = new List<Category>
            {
                new Category { Name = "Breakfast" },
                new Category { Name = "Lunch" },
                new Category { Name = "Dinner" }
            };
            categories.ForEach(c => context.Categories.AddOrUpdate(p => p.Name, c));
            context.SaveChanges();

            // Thêm dữ liệu mẫu cho Recipes
            var recipes = new List<Recipe>
            {
                new Recipe { Title = "Pancakes", Description = "Fluffy breakfast pancakes", Ingredients = "Flour, Milk, Egg", Steps = "1. Mix ingredients. 2. Cook on pan.", ImageUrl = "/Content/images/pancakes.jpg", CategoryId = 1 },
                new Recipe { Title = "Chicken Soup", Description = "Warm chicken soup", Ingredients = "Chicken, Vegetables, Water", Steps = "1. Boil chicken. 2. Add vegetables.", ImageUrl = "/Content/images/chickensoup.jpg", CategoryId = 2 },
                new Recipe { Title = "Grilled Salmon", Description = "Healthy dinner option", Ingredients = "Salmon, Lemon, Salt", Steps = "1. Marinate salmon. 2. Grill.", ImageUrl = "/Content/images/salmon.jpg", CategoryId = 3 },
                new Recipe { Title = "Omelette", Description = "Quick egg dish", Ingredients = "Egg, Cheese, Salt", Steps = "1. Beat eggs. 2. Cook with cheese.", ImageUrl = "/Content/images/omelette.jpg", CategoryId = 1 },
                new Recipe { Title = "Beef Stew", Description = "Rich beef stew", Ingredients = "Beef, Carrot, Potato", Steps = "1. Cook beef. 2. Add vegetables.", ImageUrl = "/Content/images/beefstew.jpg", CategoryId = 2 },
                new Recipe { Title = "Vegetable Curry", Description = "Spicy veggie curry", Ingredients = "Vegetables, Curry Paste", Steps = "1. Cook veggies. 2. Add curry.", ImageUrl = "/Content/images/curry.jpg", CategoryId = 3 },
                new Recipe { Title = "French Toast", Description = "Sweet breakfast", Ingredients = "Bread, Egg, Sugar", Steps = "1. Dip bread. 2. Fry.", ImageUrl = "/Content/images/frenchtoast.jpg", CategoryId = 1 },
                new Recipe { Title = "Pasta Primavera", Description = "Fresh pasta dish", Ingredients = "Pasta, Vegetables", Steps = "1. Boil pasta. 2. Mix with veggies.", ImageUrl = "/Content/images/pasta.jpg", CategoryId = 2 },
                new Recipe { Title = "Roast Chicken", Description = "Juicy roast chicken", Ingredients = "Chicken, Herbs", Steps = "1. Season chicken. 2. Roast.", ImageUrl = "/Content/images/roastchicken.jpg", CategoryId = 3 },
                new Recipe { Title = "Scrambled Eggs", Description = "Simple breakfast", Ingredients = "Egg, Butter", Steps = "1. Beat eggs. 2. Scramble.", ImageUrl = "/Content/images/scrambledeggs.jpg", CategoryId = 1 }
            };
            recipes.ForEach(r => context.Recipes.AddOrUpdate(p => p.Title, r));
            context.SaveChanges();

            // Tạo vai trò "Admin" nếu chưa tồn tại
            var roleManager = new RoleManager<IdentityRole>(new RoleStore<IdentityRole>(context));
            if (!roleManager.RoleExists("Admin"))
            {
                var roleResult = roleManager.Create(new IdentityRole("Admin"));
            }

            // Thêm tài khoản Admin theo yêu cầu
            if (!context.Users.Any(u => u.UserName == "admin123"))
            {
                var userStore = new UserStore<ApplicationUser>(context);
                var userManager = new UserManager<ApplicationUser>(userStore);
                var user = new ApplicationUser { UserName = "admin123", Email = "admin@example.com" };
                var result = userManager.Create(user, "12345678");
                if (result.Succeeded)
                {
                    userManager.AddToRole(user.Id, "Admin");
                }
            }
        }
    }
}