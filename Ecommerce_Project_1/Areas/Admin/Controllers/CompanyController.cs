using Ecommerce_Project_1.Models;
using Ecommerce_Project_1.Utility;
using Ecommercer_Project_1.DataAccess.Repository.IRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce_Project_1.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SP.Role_Admin)]
    public class CompanyController : Controller
    {
        private readonly IUnitOfWork _unitofwork;
        public CompanyController(IUnitOfWork unitofwork)
        {
            _unitofwork = unitofwork;
        }
        public IActionResult Index()
        {
            return View();
        }
        #region APIs
        [HttpGet]
        public IActionResult GetAll()
        {
            return Json(new { data = _unitofwork.Company.GetAll()});
        }
        [HttpDelete]
        public IActionResult Delete(int id)
        {
            var CompanyInDb = _unitofwork.Company.Get(id);
            if (CompanyInDb != null)
                return Json(new { success = false, message = "Something Went Wrong During Deletion of Data" });
            _unitofwork.Company.Equals(CompanyInDb);
            _unitofwork.save();
            return Json(new { success = true, message = "Data Deleted Successfully" });
        }
        #endregion

        public IActionResult Upsert(int? id)
        {
            Company company = new Company();
            if (id == null) return View(company);
            company=_unitofwork.Company.Get(id.GetValueOrDefault());
            if (company == null) return NotFound(); ;
             return View(company);
        }
        [HttpPost]
        public IActionResult Upsert(Company company)
        {
            if(company == null) return BadRequest();
            if (!ModelState.IsValid) return View(company);
            if (company.Id == 0)
                _unitofwork.Company.Add(company);
            else
                _unitofwork.Company.Update(company);
            _unitofwork.save();
            return RedirectToAction("Index");


        }

    }
}
