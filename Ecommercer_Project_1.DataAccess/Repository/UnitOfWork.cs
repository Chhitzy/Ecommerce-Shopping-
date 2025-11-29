using Ecommerce_Project_1.Data;
using Ecommerce_Project_1.Models;
using Ecommercer_Project_1.DataAccess.Repository.IRepository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommercer_Project_1.DataAccess.Repository
{
    public class UnitOfWork:IUnitOfWork
    {
        private readonly ApplicationDbContext _context;

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
            Category = new CategoryRepository(context);
            CoverType = new CoverTypeRepository(context);
            Product = new ProductRepository(context);
            Company = new CompanyRepository(context);
            SP_CALL = new SP_CALL(context);
            ShoppingCart= new ShoppingCartRepository(context);
            OrderHeader= new OrderHeaderRepository(context);
            OrderDetail= new OrderDetailRepository(context);    
        }
        public ICategoryRepository Category { private set; get; }
        public ICoverTypeRepository CoverType { private set; get; }
        public IProductRepository Product { private set; get; }
        public ISP_CALL SP_CALL { private set; get; }
        public ICompanyRepository Company { private set; get; }
        public IShoppingCartRepository ShoppingCart { private set; get; }
        public IOrderHeaderRepository OrderHeader { private set; get; }
        public IOrderDetailRepository OrderDetail { private set; get; }
        public void save()=>_context.SaveChanges();
        
    }

}
