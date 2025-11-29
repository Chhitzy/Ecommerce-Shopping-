using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce_Project_1.Models
{
    public class Product
    {
        public int Id { get; set; }
        [Required]
        public String Title { get; set; }
        [Required]
        public String Description { get; set; }
        [Required]
        public String Author { get; set; }
        [Required]
        public string ISBN { get; set; }
        [Required]
        [Range(1,1000)]
        public double ListPrice { get; set; }
        [Required]
        [Range(1,1000)]
        public double Price { get; set; }
        [Required]
        [Range(1,1000)]
        public double Price50 { get; set; }
        [Required]
        [Range(1,1000)]
        public double Price100 { get; set; }
        [Display(Name = "Image Url")]
        public String ImageUrl { get; set; }
        [Required]
        [Display(Name="Category")]
        public int CategoryId { get; set; }

        public Category Category { get; set; }
        [Required]
        [Display(Name="CoverType")]
        public int CoverTypeId { get; set; }
        public CoverType CoverType { get; set; }
    }
}
