using System.Diagnostics;
using System.Security.Claims;
using Ecommerce_Project_1.Models;
using Ecommerce_Project_1.Models.ViewModels;
using Ecommerce_Project_1.Utility;
using Ecommercer_Project_1.DataAccess.Repository.IRepository;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace Ecommerce_Project_1.Areas.Customer.Controllers
{

    [Area("Customer")]

    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IUnitOfWork _unitofworkRepository;


        public HomeController(ILogger<HomeController> logger,IUnitOfWork unitofworkRepository)
        {
            _logger = logger;
            _unitofworkRepository = unitofworkRepository;
        }


        public IActionResult Index()
        {
            var productList = _unitofworkRepository.Product.GetAll(includeProperties: "Category,CoverType");
            var claimsIdentity = (ClaimsIdentity)User.Identity;
            var claims = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier);
            if(claims != null)
            {
                var count = _unitofworkRepository.ShoppingCart.GetAll(sc => sc.ApplicationUserId == claims.Value).ToList().Count;
                HttpContext.Session.SetInt32(SP.Sr_CartCountSession,count);
            }
            return View(productList);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }

        public IActionResult Details (int id)
        {
            var ProductInDb = _unitofworkRepository.Product.FirstOrDefault(p => p.Id == id, includeProperties: "Category,CoverType");
            if (ProductInDb == null) return NotFound();
            var shoppingCart = new ShoppingCart()
            {
                Product = ProductInDb,
                ProductId = ProductInDb.Id
            };
            return View(shoppingCart);
;        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public IActionResult  Details (ShoppingCart shoppingCart)
        {
            shoppingCart.Id = 0;
            if (ModelState.IsValid)
            {
                var claimsIdentity = (ClaimsIdentity)(User.Identity);
                var claims = claimsIdentity.FindFirst(ClaimTypes.NameIdentifier);
                if (claims == null) return NotFound();
                shoppingCart.ApplicationUserId = claims.Value;
                var shoppingCartInDb = _unitofworkRepository.ShoppingCart.FirstOrDefault(sc => sc.ApplicationUserId == claims.Value && sc.ProductId == shoppingCart.ProductId);
                if (shoppingCartInDb == null)
                    _unitofworkRepository.ShoppingCart.Add(shoppingCart);
                else
                    shoppingCartInDb.count += shoppingCart.count;
                _unitofworkRepository.save();
                return RedirectToAction(nameof(Index));
                    
            }
            else
            {
                var ProductInDb = _unitofworkRepository.Product.FirstOrDefault(p => p.Id == shoppingCart.Id, includeProperties: "Category,CoverType");
                if (ProductInDb == null) return NotFound();
                var shoppingCartEdit = new ShoppingCart()
                {
                    Product = ProductInDb,
                    ProductId = ProductInDb.Id
                };
                return View(shoppingCartEdit);
            }
        }

        
    }
}
