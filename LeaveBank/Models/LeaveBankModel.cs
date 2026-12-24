using LeaveSell.BusinessClass;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LeaveSell.Models
{
  
    public static class UsersADInfo
    {
       public static List<ADUserInfo> ADUsers = LeaveBankModel.ListofUsers();
    }
    public class LeaveBankModel
    {

        [Key]
        public int ID { get; set; }

        [Required]
        [EmployeeIDValidator]
        public string EmployeeID { get; set; }

        [Required]
        public string LastName { get; set; }

        [Required]
        public string FirstName { get; set; }

        [Required]

        public string UserEmail { get; set; }

        [Required]
        public string Department { get; set; }

        [Required]

        public string Title { get; set; }

        [Required]

        public string ContactPhone { get; set; }


        [Required]
        [HoursToDonateValidate]
        public int NumOfHoursToDonate { get; set; }

        [Display(Name = "Consent Election")]
        [Range(typeof(bool), "true", "true", ErrorMessage = "The field consent election must be checked.")]
        public bool ConsentElection { get; set; }

        public DateTime DateSubmitted { get; set; }


        public IEnumerable<SelectListItem> HoursToSell { get; set; }



        public LeaveBankModel()
        {
            //get AD and verify EEID
       

            var UserInfo = UsersADInfo.ADUsers.Where(x => x.LoginName.ToLower() == HttpContext.Current.User.Identity.Name.ToLower()).FirstOrDefault();

            if (UserInfo != null)
            {
                LastName = UserInfo.lastName;
                FirstName = UserInfo.firstName;
                UserEmail = UserInfo.Email;
                Department = UserInfo.Department;
                Title = UserInfo.jobTitle;
                ContactPhone = UserInfo.Phone;
            }

            else
            {
                LastName = "can't find last name";
                FirstName = "can't find first name";
                UserEmail = "developer@public.example.com";
                Department = "can't find department";
                Title = "can't find job title";
                ContactPhone = "can't find phone number";
                
            }

        
            DateSubmitted = DateTime.Now;
        }


        public static List<ADUserInfo> ListofUsers()
        {
            FindADUsers ADUsers = new FindADUsers();

            var UsersInAD = ADUsers.TotalUsersInPublic();

            return UsersInAD;
        }

      

    }






}