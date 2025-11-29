using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ecommerce_Project_1.Utility
{
    public static class SP
    {
        //CoverType SP
        public const string GetCoverTypes = "SP_GetCoverTypes";
        public const string GetCoverType = "SP_GetCoverType";
        public const string CreateCoverType = "SP_CreateCoverType";
        public const string UpdateCoverType = "SP_UpdateCoverType;";
        public const string DeleteCoverType = "SP_DeleteCoverType";

        //Roles
        public const string Role_Admin = "admin";
        public const string Role_Employee = "Employee_User";
        public const string Role_Company = "Company_User";
        public const string Role_Individual = "Individual_User";

        //Session
        public const string Sr_CartCountSession = "CartCountSession";
        //orderstatus
        public const string OrderStatusPending = "Pending";
        public const string OrderStatusApproved = "Approved";
        public const string OrderStatusInProgress = "Processing";
        public const string OrderStatusShipped = "Shipped";
        public const string OrderStatusCancelled = "Cancelled";
        public const string OrderStatusRefunded = "Refunded";
       


        public static double GetPriceBasedOnQuantity(double quantity, double price, double price50, double price100)
        {
            if (quantity < 50)
            {
                return price;
            }
            else if (quantity < 100) {
                return price50;
            }
            else
            {
                return price100;
            }
        }
    }
}
