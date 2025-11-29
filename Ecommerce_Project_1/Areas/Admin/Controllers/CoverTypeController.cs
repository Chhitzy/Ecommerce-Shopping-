using Dapper;
using Ecommerce_Project_1.Models;
using Ecommerce_Project_1.Utility;
using Ecommercer_Project_1.DataAccess.Repository.IRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce_Project_1.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SP.Role_Admin + "," + SP.Role_Employee)]
    public class CoverTypeController : Controller
    {
        private readonly IUnitOfWork _unitofwork;

        public CoverTypeController(IUnitOfWork unitofwork)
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
            return Json(new {data = _unitofwork.SP_CALL.List<CoverType>(SP.GetCoverTypes)});
        }

        [HttpDelete]
        public IActionResult Delete(int id)
        {       

            DynamicParameters param = new DynamicParameters();
            param.Add("id", id);
            var coverTypeInDb = _unitofwork.SP_CALL.OneRecord<CoverType>(SP.GetCoverType,param);
            if (coverTypeInDb == null)
            {
                return Json(new { success = false, message = "Something Went Wrong While Deleting !!" });
            }
            _unitofwork.SP_CALL.Execute(SP.DeleteCoverType, param);
                return Json(new { success = true, message = "Data Deleted Successfully!!" });
        }

            #endregion

        public IActionResult Upsert (int? id)
        {
            CoverType covertype = new CoverType();
            if (id == null) return View(covertype);
            DynamicParameters param = new DynamicParameters();
            param.Add("id", id.GetValueOrDefault());
            covertype = _unitofwork.SP_CALL.OneRecord<CoverType>(SP.GetCoverType,param);
            if (covertype == null) return NotFound();
            return View(covertype);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]

        public IActionResult Upsert (CoverType covertype)
        {
            if (covertype == null) return NotFound();
            if (!ModelState.IsValid) return View(covertype);
            DynamicParameters param = new DynamicParameters();
            param.Add("name", covertype.Name);
            if (covertype.Id == 0)
                _unitofwork.SP_CALL.Execute(SP.CreateCoverType, param);
            else
            {
                param.Add("id",covertype.Id);
                _unitofwork.SP_CALL.Execute(SP.UpdateCoverType, param);
            }
            return RedirectToAction(nameof(Index));
        }
        }
    }
