using System;
using System.Collections.Generic;
using System.DirectoryServices;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace LeaveSell.BusinessClass
{
    public class FindADUsers
    {
        public List<SelectListItem> SearchUserAD(string User)
        {
            var userFound = new List<SelectListItem>();

            using (DirectoryEntry entry = new DirectoryEntry("LDAP://DC=example,DC=com"))
            {


                using (DirectorySearcher search = new DirectorySearcher(entry))
                {
                    //find just public user with objectclass
                    search.Filter = "(&(objectClass=user)(anr=" + User + "*))";
                    ////find all users
                    //  search.Filter = "(&(anr=" + User + "*))";
                    search.PropertiesToLoad.Add("givenName");   // first name
                    search.PropertiesToLoad.Add("sn");          // last name
                    search.PropertiesToLoad.Add("mail");        // smtp mail address
                    search.PropertiesToLoad.Add("SAMAccountName");
                    search.PropertiesToLoad.Add("Name");
                    search.PropertiesToLoad.Add("department");
                    search.PropertiesToLoad.Add("employeeID");

                    // perform the search

                    foreach (SearchResult result in search.FindAll())
                    {

                        string Email = string.Empty;

                        string Login = string.Empty;

                        string Name = string.Empty;

                        string department = string.Empty;

                        string employeeID = string.Empty;


                        //ResultPropertyValueCollection valueCollection = result.Properties["title"];


                        if ((result.Properties["mail"] != null && result.Properties["mail"].Count > 0) && (result.Properties["employeeID"] != null && result.Properties["employeeID"].Count > 0))
                        //if ((result.Properties["mail"] != null && result.Properties["mail"].Count > 0))
                        {


                            Email = result.Properties["mail"][0].ToString();
                            Login = result.Properties["SAMAccountName"][0].ToString();
                            Name = result.Properties["Name"][0].ToString();
                            department = result.Properties["department"][0].ToString();

                            employeeID = result.Properties["employeeID"][0].ToString();

                            userFound.Add(new SelectListItem()
                            {
                                Text = Name + " | " + Email + " | " + Login + " | " + employeeID,
                                Value = employeeID

                            });

                        }


                    }

                }
            }

            return userFound;
        }


    

        //maybe return tuple to make it faster of independent user search.
        public List<ADUserInfo> TotalUsersInPublic()
        {
            int count = 1;
            List<ADUserInfo> PublicUsers = new List<ADUserInfo>();
            using (DirectoryEntry entry = new DirectoryEntry("LDAP://DC=example,DC=com"))
            {

                using (DirectorySearcher search = new DirectorySearcher(entry))
                {
                    //find just public user with objectclass
                    search.Filter = "(&(objectClass=user)(employeeID=*))";

                    search.PropertiesToLoad.Add("Name");
                    search.PropertiesToLoad.Add("mail");
                    search.PropertiesToLoad.Add("employeeID");
                    search.PropertiesToLoad.Add("SAMAccountName");
                    search.PropertiesToLoad.Add("department");
                    search.PropertiesToLoad.Add("sn");                    
                    search.PropertiesToLoad.Add("givenname");
                    search.PropertiesToLoad.Add("title");
                    search.PropertiesToLoad.Add("telephonenumber");


                    foreach (SearchResult result in search.FindAll())
                    {
                        if ((result.Properties["employeeID"] != null && result.Properties["employeeID"].Count > 0) && (result.Properties["SAMAccountName"] != null && result.Properties["SAMAccountName"].Count > 0) && (result.Properties["mail"] != null && result.Properties["mail"].Count > 0) && result.Properties["sn"].Count>0 && result.Properties["givenname"].Count>0 && result.Properties["title"].Count>0 && result.Properties["telephonenumber"].Count>0)
                        {


                            PublicUsers.Add(new ADUserInfo()
                            {
                                count = count++,
                                EmployeeID = result.Properties["employeeID"][0].ToString(),
                                LoginName = "public\\" + result.Properties["SAMAccountName"][0].ToString(),
                                Name = result.Properties["Name"][0].ToString(),
                                Email = result.Properties["mail"][0].ToString(),
                                Department = result.Properties["department"][0].ToString(),
                                lastName = result.Properties["sn"][0].ToString(),
                                firstName = result.Properties["givenname"][0].ToString(),
                                jobTitle = result.Properties["title"][0].ToString(),
                                Phone = result.Properties["telephonenumber"][0].ToString()
                               

                            });
                        }
                    }


                    //var jsonFormatData = JsonConvert.SerializeObject(PublicUsers, Formatting.Indented);

                    //File.WriteAllText(@"C:\\temp\\data.json", jsonFormatData);

                }


            }

            return PublicUsers;
        }


    }

    public class ADUserInfo
    {

        public int count { get; set; }

        public string EmployeeID { get; set; }
        public string LoginName { get; set; }

        public string Name { get; set; }
        public string Email { get; set; }
        public string Department { get; set; }

        public string lastName { get; set; }

        public string firstName { get; set; }

        public string jobTitle { get; set; }

        public string Phone { get; set; }


    }
}