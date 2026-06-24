using BulkyWeb.Data;
using BulkyWeb.Models;
using Microsoft.AspNetCore.Mvc;

namespace BulkyWeb.Controllers
{
    public class CategoryController : Controller
    {
        private readonly BulkyAppDbContext _dbContext;
        public CategoryController(BulkyAppDbContext dbContext)
        {
            _dbContext = dbContext;             
        }
        public IActionResult Index()
        {
            List<Category> listCategories = _dbContext.Categories.ToList();
            return View(listCategories);
        }     
    }
}
