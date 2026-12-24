using LeaveSell.Models;
using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace LeaveSell.BusinessClass
{
    public class EmployeeIDValidator: ValidationAttribute //rangeatritubte
    {
        //public EmployeeIDRangeAttribute()
        //    :base (typeof(string), CurUserEEID(), CurUserEEID())
        //{

        //}

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
           if (value != null)
            {
                string EEID = value.ToString();

                if (EEID == CurUserEEID())
                {
                    return ValidationResult.Success;
                }

                else
                {
                    return new ValidationResult("Enter a valid EmployeeID based on your login");
                }

            }

           else
            {
                return new ValidationResult("" + validationContext.DisplayName + " is required");
            }
        }

        public static string CurUserEEID()
        {

            var UserInfo = UsersADInfo.ADUsers.Where(x => x.LoginName.ToLower() == HttpContext.Current.User.Identity.Name.ToLower()).FirstOrDefault();

            //for testing purposes

            //var UserInfo = UsersADInfo.ADUsers.Where(x => x.LoginName.ToLower() == "public\\user05").FirstOrDefault();

            if (UserInfo != null)
            {
                return UserInfo.EmployeeID;
            }
            else return "not found";
            

        }
    }
}