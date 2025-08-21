using DataAccess.Repository.IRepository;
using Microsoft.AspNetCore.Mvc;
using Models;

namespace LibraryManagerMVC_MSSV.Controllers
{
    public class CategoryController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public CategoryController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            List<Category> categoryList = _unitOfWork.Category.GetAll().ToList();
            
            // Create a dictionary to store book count for each category
            Dictionary<int, int> bookCountByCategory = new Dictionary<int, int>();
            
            foreach (var category in categoryList)
            {
                int bookCount = _unitOfWork.Book.GetAll(b => b.CategoryId == category.CategoryId).Count();
                bookCountByCategory[category.CategoryId] = bookCount;
            }
            
            ViewBag.BookCountByCategory = bookCountByCategory;
            return View(categoryList);
        }
    }
}
