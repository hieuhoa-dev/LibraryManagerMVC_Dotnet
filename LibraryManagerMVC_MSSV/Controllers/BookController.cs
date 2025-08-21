using DataAccess.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Models;
using DataAccess.Repository.IRepository;

namespace Controllers
{
    public class BookController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public BookController(IUnitOfWork db)
        {
            _unitOfWork = db;
        }

        public IActionResult Index()
        {
            List<Book> bookList = _unitOfWork.Book.GetAll(includeProperties: "Category").ToList();
            return View(bookList);
        }

        public IActionResult Details(int id)
        {
            Book book = _unitOfWork.Book.Get(u => u.BookId == id, includeProperties: "Category");
            if (book == null)
            {
                return NotFound();
            }
            return View(book);
        }

        public IActionResult GetByCategory(int categoryId)
        {
            List<Book> bookList = _unitOfWork.Book.GetAll(u => u.CategoryId == categoryId, includeProperties: "Category").ToList();
            ViewBag.CategoryName = _unitOfWork.Category.Get(u => u.CategoryId == categoryId)?.CategoryName;
            return View("Index", bookList);
        }

        public IActionResult Create()
        {
            IEnumerable<SelectListItem> CategoryList = _unitOfWork.Category.GetAll()
                .Select(u => new SelectListItem
                {
                    Text = u.CategoryName,
                    Value = u.CategoryId.ToString()
                });
            ViewBag.CategoryList = CategoryList;
            return View();
        }

        [HttpPost]
        public IActionResult Create(Book book)
        {
            // Additional custom validation
            if (book.PublishedYear > DateTime.Now.Year)
            {
                ModelState.AddModelError("PublishedYear", "Năm xuất bản không thể lớn hơn năm hiện tại");
            }

            // Check if ISBN already exists
            var existingBook = _unitOfWork.Book.Get(b => b.ISBN == book.ISBN);
            if (existingBook != null)
            {
                ModelState.AddModelError("ISBN", "ISBN này đã tồn tại trong hệ thống");
            }

            // Check if category exists
            if (book.CategoryId > 0)
            {
                var categoryExists = _unitOfWork.Category.Get(c => c.CategoryId == book.CategoryId);
                if (categoryExists == null)
                {
                    ModelState.AddModelError("CategoryId", "Danh mục được chọn không tồn tại");
                }
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _unitOfWork.Book.Add(book);
                    _unitOfWork.Save();
                    TempData["Success"] = "Sách đã được tạo thành công!";
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    TempData["Error"] = "Có lỗi xảy ra khi tạo sách: " + ex.Message;
                }
            }

            // If validation fails, reload category list
            IEnumerable<SelectListItem> CategoryList = _unitOfWork.Category.GetAll()
                .Select(u => new SelectListItem
                {
                    Text = u.CategoryName,
                    Value = u.CategoryId.ToString()
                });
            ViewBag.CategoryList = CategoryList;
            return View(book);
        }

        public IActionResult Edit(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }
            var bookFromDb = _unitOfWork.Book.Get(u => u.BookId == id);

            if (bookFromDb == null)
            {
                return NotFound();
            }
            
            IEnumerable<SelectListItem> CategoryList = _unitOfWork.Category.GetAll()
                .Select(u => new SelectListItem
                {
                    Text = u.CategoryName,
                    Value = u.CategoryId.ToString()
                });
            ViewBag.CategoryList = CategoryList;
            return View(bookFromDb);
        }

        [HttpPost]
        public IActionResult Edit(Book obj)
        {
            // Additional custom validation
            if (obj.PublishedYear > DateTime.Now.Year)
            {
                ModelState.AddModelError("PublishedYear", "Năm xuất bản không thể lớn hơn năm hiện tại");
            }

            // Check if ISBN already exists (but not for the current book)
            var existingBook = _unitOfWork.Book.Get(b => b.ISBN == obj.ISBN && b.BookId != obj.BookId);
            if (existingBook != null)
            {
                ModelState.AddModelError("ISBN", "ISBN này đã tồn tại trong hệ thống");
            }

            // Check if category exists
            if (obj.CategoryId > 0)
            {
                var categoryExists = _unitOfWork.Category.Get(c => c.CategoryId == obj.CategoryId);
                if (categoryExists == null)
                {
                    ModelState.AddModelError("CategoryId", "Danh mục được chọn không tồn tại");
                }
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _unitOfWork.Book.Update(obj);
                    _unitOfWork.Save();
                    TempData["Success"] = "Sách đã được cập nhật thành công!";
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    TempData["Error"] = "Có lỗi xảy ra khi cập nhật sách: " + ex.Message;
                }
            }

            // If validation fails, reload category list
            IEnumerable<SelectListItem> CategoryList = _unitOfWork.Category.GetAll()
                .Select(u => new SelectListItem
                {
                    Text = u.CategoryName,
                    Value = u.CategoryId.ToString()
                });
            ViewBag.CategoryList = CategoryList;
            return View(obj);
        }

        [HttpGet]
        public IActionResult Delete(int id)
        {
            var bookObj = _unitOfWork.Book.Get(u => u.BookId == id, includeProperties: "Category");
            if (bookObj == null)
            {
                return NotFound();
            }
            return View(bookObj);
        }

        [HttpPost]
        [ActionName("Delete")]
        public IActionResult DeletePost(int id)
        {
            var obj = _unitOfWork.Book.Get(u => u.BookId == id);

            if (obj == null)
            {
                TempData["Error"] = "Không tìm thấy sách để xóa";
                return RedirectToAction("Index");
            }

            try
            {
                _unitOfWork.Book.Remove(obj);
                _unitOfWork.Save();
                TempData["Success"] = "Sách đã được xóa thành công!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Có lỗi xảy ra khi xóa sách: " + ex.Message;
            }

            return RedirectToAction("Index");
        }
    }
}
