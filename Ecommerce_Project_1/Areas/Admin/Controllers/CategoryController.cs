using Ecommerce_Project_1.Models;
using Ecommerce_Project_1.Utility;
using Ecommercer_Project_1.DataAccess.Repository;
using Ecommercer_Project_1.DataAccess.Repository.IRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce_Project_1.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles=SP.Role_Admin+","+SP.Role_Employee)]

    public class CategoryController : Controller
    {
        private readonly IUnitOfWork _unitofwork;
        public CategoryController(IUnitOfWork unitofwork)
        {
            _unitofwork = unitofwork;

        }
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Upsert(int ?id) {

            Category category = new Category();
            if (id == null) return View(category);

            category = _unitofwork.Category.Get(id.GetValueOrDefault());
            if (category == null) return NotFound();
            return View(category);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]

        public IActionResult Upsert(Category category)
        {
            if (category == null) return NotFound();
            if (!ModelState.IsValid) return View(category);
            if(category.Id ==0)
                _unitofwork.Category.Add(category);
            else
                _unitofwork.Category.Update(category);
            _unitofwork.save();
            return RedirectToAction(nameof(Index));
        }


        #region Apis
        [HttpGet]
        public IActionResult GetAll()
        {
            var CategoryList = _unitofwork.Category.GetAll();
            return Json(new {data =CategoryList});
        }
        [HttpDelete]
        public IActionResult Delete(int id)
        {
            var categoryInDb = _unitofwork.Category.Get(id);
            if (categoryInDb == null)
                return Json(new { success = false,message = "Something Went Wrong While Delete Data!!!" });
            _unitofwork.Category.Remove(categoryInDb);
            _unitofwork.save();
            return Json(new { successs = true, message = "Data Deleted Successfully" });
        }
    }
}

#endregion
