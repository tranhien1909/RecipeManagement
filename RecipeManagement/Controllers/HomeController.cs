using RecipeManagement.Models;
using System.Linq;
using System.Web.Mvc;

namespace RecipeManagement.Controllers
{
    public class HomeController : Controller
    {
        private RecipeContext db = new RecipeContext();

        public ActionResult Index()
        {
            var recipes = db.Recipes.ToList();
            return View(recipes);
        }

        public ActionResult Details(int id)
        {
            var recipe = db.Recipes.Find(id);
            if (recipe == null) return HttpNotFound();
            return View(recipe);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}