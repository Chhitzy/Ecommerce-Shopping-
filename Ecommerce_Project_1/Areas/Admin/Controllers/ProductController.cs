using Ecommerce_Project_1.Models;
using Ecommerce_Project_1.Models.ViewModels;
using Ecommerce_Project_1.Utility;
using Ecommercer_Project_1.DataAccess.Repository.IRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Ecommerce_Project_1.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = SP.Role_Admin + "," + SP.Role_Employee)]
    public class ProductController : Controller
    {
        private readonly IUnitOfWork _unitofwork;
        private readonly IWebHostEnvironment _webHostEnvironment;

        public ProductController(IUnitOfWork unitofwork,IWebHostEnvironment webHostEnvironment )
        {
            _unitofwork = unitofwork;
            _webHostEnvironment = webHostEnvironment;
        }

        public IActionResult Index()
        {
            return View();
        }

        #region APIs

        [HttpGet]
        public IActionResult GetAll()
        {
            return Json(new { data = _unitofwork.Product.GetAll() });
        }
        [HttpDelete]

        public IActionResult Delete(int id)
        {
            var ProductInDb = _unitofwork.Product.Get(id);
            if (ProductInDb == null)
            {
                return Json(new { success = false, message = "Something Went Wrong Deleting The Data" });
            }
            _unitofwork.Product.Remove(ProductInDb);
            _unitofwork.save();
            return Json(new { success = true, message = "Data Has Been Deleted Successfully" });
        }
        #endregion
        public IActionResult Upsert(int? id)
        {
            ProductVM ProductVM = new ProductVM()
            {
                Product = new Product(),
                CategoryList = _unitofwork.Category.GetAll().Select(cl => new SelectListItem()
                {
                    Text = cl.Name,
                    Value = cl.Id.ToString()
                }),
                CoverTypeList = _unitofwork.CoverType.GetAll().Select(ctl => new SelectListItem()
                {
                    Text = ctl.Name,
                    Value = ctl.Id.ToString()
                }),
            };
            if (id == null) return View(ProductVM);
            ProductVM.Product = _unitofwork.Product.Get(id.GetValueOrDefault());
            if (ProductVM.Product == null)
                return NotFound();
            return View(ProductVM);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Upsert(ProductVM productVM)
        {
            if (ModelState.IsValid)
            {
                var webRootPath = _webHostEnvironment.WebRootPath;
                var files = HttpContext.Request.Form.Files;
                if (files.Count() > 0)
                {
                    var fileName = Guid.NewGuid().ToString();
                    var extension = Path.GetExtension(files[0].FileName);
                    var uploads = Path.Combine(webRootPath, @"images/Products");
                    if (productVM.Product.Id != 0)
                    {
                        var ImageExists = _unitofwork.Product.Get(productVM.Product.Id).ImageUrl;
                        productVM.Product.ImageUrl =ImageExists;
                    }
                    if (productVM.Product.ImageUrl != null)
                    {
                        var imagePath = Path.Combine(webRootPath,productVM.Product.ImageUrl.Trim('\\'));
                        if (System.IO.File.Exists(imagePath))
                        {
                            System.IO.File.Delete(imagePath);
                        }
                    }
                    using (var fileStream = new FileStream(Path.Combine(uploads, fileName + extension), FileMode.Create))
                    {
                        files[0].CopyTo(fileStream);
                    }
                    productVM.Product.ImageUrl = @"\Images\Products\" + fileName + extension;
                }
                else
                {
                    if (productVM.Product.Id != 0)
                    {
                        var imageExists =_unitofwork.Product.Get(productVM.Product.Id).ImageUrl;
                        productVM.Product.ImageUrl = imageExists;
                    }
                }
                if(productVM.Product.Id == 0)
                    _unitofwork.Product.Add(productVM.Product);
                else
                    _unitofwork.Product.Update(productVM.Product);
                _unitofwork.save();
                return RedirectToAction("Index");
            }
            else
            {
                productVM = new ProductVM()
                {
                    Product = new Product(),
                    CategoryList = _unitofwork.Category.GetAll().Select(cl => new SelectListItem()
                    {
                        Text = cl.Name,
                        Value = cl.Id.ToString()
                    }),
                    CoverTypeList =_unitofwork.CoverType.GetAll().Select(ctl=> new SelectListItem()
                    {
                        Text= ctl.Name,
                        Value = ctl.Id.ToString()
                    }),
                };
                if(productVM.Product.Id != 0)
                {
                    productVM.Product=_unitofwork.Product.Get(productVM.Product.Id);
                }
                return View(productVM); 

            }
        }
    }
}
