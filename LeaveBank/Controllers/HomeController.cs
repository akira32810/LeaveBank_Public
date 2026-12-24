using LeaveSell;
using LeaveSell.BusinessClass;
using LeaveSell.Context;
using LeaveSell.Models;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace LeaveBank.Controllers
{
    public class HomeController : Controller
    {

        string EmailServer = ConfigurationManager.AppSettings["EmailSMTPServer"];
        string DNEmail = "noreply@public.example.com";

        [HttpGet]
        public ActionResult Index()
        {

         
            LeaveBankModel mymodel = new LeaveBankModel();
        
            mymodel.HoursToSell = HoursAvail();

            //test
            //var EmpID = UsersADInfo.ADUsers.Where(x => x.LoginName.ToLower() == "public\\user05").FirstOrDefault();

            //get #of personal hours

            var EmpID = UsersADInfo.ADUsers.Where(x => x.LoginName.ToLower() == User.Identity.Name.ToLower()).FirstOrDefault();




            if (EmpID != null)
            {
                ViewBag.EmpIDLoginName = EmpID.LoginName;
                ViewBag.CurrentLoginName = User.Identity.Name;
                ViewBag.EmployeeID = EmpID.EmployeeID;


                ViewBag.NumOfPersonalHours = remainingHoursPT();

                //get the orig hire date here
                ViewBag.EmpDateHire = GetHireDate(EmpID.EmployeeID);

                ViewBag.GrandFatheredIn = GrandFatheredIN(EmpID.EmployeeID);
            }

            return View(mymodel);
        }



        public ActionResult Log()
        {
            var db = new LeaveBankLogContext();

            var list = db.LSM.ToList();

            return View(list);
        }


        [HttpPost]
        public ActionResult Index(LeaveBankModel mymodel, string inhiddenNumberOfHoursRemain, string inhiddenEmpDateHire)
        {

            ViewBag.NumOfPersonalHours = inhiddenNumberOfHoursRemain;
            ViewBag.EmpDateHire = inhiddenEmpDateHire;
            mymodel.HoursToSell = HoursAvail();

            if (ModelState.IsValid)
            {

                //save to DB first
                using (var db = new LeaveBankLogContext())
                {
                    db.LSM.Add(mymodel);
                    db.SaveChanges();
                };

             
                

                //email
                EmailClass mymail = new EmailClass();
                mymail.mailservername = EmailServer;
                mymail.fromEmail = DNEmail;
                mymail.mailToUser = mymodel.UserEmail;
                //mymail.mailToPayroll = "staff1@public.example.com";
               // mymail.mailToPayroll = "developer@public.example.com";
                mymail.mailSubject = "Leave Bank from " + mymodel.LastName + ", " + mymodel.FirstName;

                mymail.mailBody += "EmployeeID: " + mymodel.EmployeeID + "<br/>";
                mymail.mailBody += "Name: " + mymodel.LastName + ", " + mymodel.FirstName + "<br/>";
                mymail.mailBody += "Department: " + mymodel.Department + "<br/>";
                mymail.mailBody += "Title: " + mymodel.Title + "<br/>";
                mymail.mailBody += "Contact Phone: " + mymodel.ContactPhone + "<br/>";

                //mymail.mailBody += "User has <b>" + inhiddenNumberOfHoursRemain.ToString() + "</b> hours of personal time left <br/>";
                mymail.mailBody += "# of hours to donate requested: " + mymodel.NumOfHoursToDonate + "<br/>";

                mymail.SendMail();

                return RedirectToAction("About");
            }

            return View(mymodel);
        }

        public ActionResult About()
        {
            
            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";

            return View();
        }

        public string remainingHoursPT()
        {
            //for testing purposes
            //var EmpID = UsersADInfo.ADUsers.Where(x => x.LoginName.ToLower() == "public\\user05").FirstOrDefault();
            var EmpID = UsersADInfo.ADUsers.Where(x => x.LoginName.ToLower() == User.Identity.Name.ToLower()).FirstOrDefault();
            if (EmpID != null)
            {
                var result = GetRemainingHours.GetKronosHours(EmpID.EmployeeID);
                if (result.Rows.Count > 0)
                {
                    return result.Rows[0]["HoursLeft"].ToString();

                }
                return "";
            }

            else return "";
        }


        public List<SelectListItem> HoursAvail()
        {

            List<SelectListItem> HoursAvails = new List<SelectListItem>();

           // string hours = remainingHoursPT();


            HoursAvails.Add(new SelectListItem
            {
                Text = "20",
                Value = "20"
            });


            HoursAvails.Add(new SelectListItem
            {
                Text = "40",
                Value = "40"
            });



            //if (!string.IsNullOrEmpty(hours))
            //{
            //    double hoursRemain = Convert.ToDouble(hours);

            //    HoursAvails.Add(new SelectListItem
            //    {
            //        Text = "---Select hours to sell back---"
            //    });

            //    if (hoursRemain >= 100)
            //    {
            //        HoursAvails.Add(new SelectListItem
            //        {
            //            Text = "20",
            //            Value = "20"
            //        });
            //    }
            //    if (hoursRemain >=200)
            //    {                   

            //        HoursAvails.Add(new SelectListItem
            //        {
            //            Text = "40",
            //            Value = "40"
            //        });
            //    }


            //}


            return HoursAvails;
        }

        public string GetHireDate(string personNum)
        {
            KV_EmployeeContext dbEmp = new KV_EmployeeContext();

            var getEmployeeDate = dbEmp.KV_EMPLOYEE.Where(x => x.personnum == personNum).Select(x=>x.orig_hire).FirstOrDefault();

            if (getEmployeeDate != null)
            {

                return getEmployeeDate;
            }

            return "";
           
        }

        public bool GrandFatheredIN(string EmpID)
        {
            GrandFatheredInContext dbLBank = new GrandFatheredInContext();

            var ExistEmpGrand = dbLBank.GrandFatheredInLeaveBanks.Where(x => x.EEID == EmpID).FirstOrDefault();

            if (ExistEmpGrand != null)
            {
                return true;
            }

            return false;

        }

        public void SaveLogToExcel()
        {
            var grid = new GridView();
            var db = new LeaveBankLogContext();

            var list = db.LSM.ToList();

            grid.DataSource = from data in list.OrderBy(x => x.DateSubmitted)
                              select new
                              {
                                  EmployeeID = data.EmployeeID,
                                  LastName = data.LastName,
                                  Firstname = data.FirstName,
                                  Email = data.UserEmail,
                                  Department = data.Department,
                                  Title = data.Title,
                                  ContactPhone = data.ContactPhone,
                                  HoursToSell = data.NumOfHoursToDonate,
                                  DateSubmitted = data.DateSubmitted
                              };

            grid.DataBind();

            Response.ClearContent();
            Response.AddHeader("content-disposition", "attachment; filename=LeaveBankLog.xls");
            Response.ContentType = "application/excel";
            StringWriter sw = new StringWriter();
            HtmlTextWriter htmlTextWriter = new HtmlTextWriter(sw);

            grid.RenderControl(htmlTextWriter);
            Response.Write(sw.ToString());
            Response.End();

        }

    }
}