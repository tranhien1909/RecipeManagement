using Microsoft.AspNet.Identity.EntityFramework;
using System.Data.Entity;

namespace RecipeManagement.Models
{
    public class RecipeContext : IdentityDbContext<ApplicationUser>
    {
        public RecipeContext() : base("DefaultConnection", throwIfV1Schema: false)
        {
        }

        public static RecipeContext Create()
        {
            return new RecipeContext();
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Recipe> Recipes { get; set; }
    }
}