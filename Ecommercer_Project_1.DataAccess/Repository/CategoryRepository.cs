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
    
       public class CategoryRepository:Repository<Category>,ICategoryRepository
        { 
            private readonly ApplicationDbContext _context;
            public CategoryRepository (ApplicationDbContext context):base(context)
            {
                _context = context;
            }
         }
    }

