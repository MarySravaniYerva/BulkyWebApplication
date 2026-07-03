using BulkyWebRazor_Temp.Data;
using BulkyWebRazor_Temp.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace BulkyWebRazor_Temp.Pages.Categories
{
    [BindProperties]
    public class DeleteModel : PageModel
    {
        private readonly RazorDbContext _dbContext;
        //[BindProperty]
        public Category Category { get; set; }
        public DeleteModel(RazorDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public void OnGet(int? id)
        {
            if (id > 0)
            {
                Category = _dbContext.Categories.Find(id);
            }
        }
        public IActionResult OnPost()
        {
            Category? obj = _dbContext.Categories.Find(Category.CategoryId);

            if (obj == null)
            {
                return NotFound();
            }
            _dbContext.Categories.Remove(obj);
            _dbContext.SaveChanges();
            TempData["success"] = "Category deleted successfully";
            return RedirectToPage("Index");
        }
    }
}
