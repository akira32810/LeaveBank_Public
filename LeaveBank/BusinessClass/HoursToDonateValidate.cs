using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace LeaveSell.BusinessClass
{
    public class HoursToDonateValidate : ValidationAttribute
    {

        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            if (value != null)
            {
                int HoursToDonate = Convert.ToInt32(value);

                if (HoursToDonate>= 8 && HoursToDonate <=40)
                {
                    return ValidationResult.Success;
                }

                else
                {
                    return new ValidationResult("Enter valid hours between 8 and 40");
                }

            }

            else
            {
                return new ValidationResult("" + validationContext.DisplayName + " is required");
            }
        }
    }
}