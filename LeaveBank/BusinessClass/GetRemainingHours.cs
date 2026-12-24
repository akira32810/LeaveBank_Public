using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace LeaveSell.BusinessClass
{
    public class GetRemainingHours
    {
        private static string KronosConn = ConfigurationManager.ConnectionStrings["KronosContext"].ConnectionString;
        public static DataTable GetKronosHours(string EID)
        {
            DataTable result = new DataTable();
            
            try
            {

                using (SqlConnection conn = new SqlConnection(KronosConn))
                {

                    using (SqlCommand cmd = new SqlCommand(@"select (select CAST(dbo.accrualimportstage.amount as decimal(9,1)) from dbo.accrualimportstage where employeeid=@EID and accrualcode='personal leave')  as HoursLeft, 
                                                            (select amount from dbo.accrualimportstage where employeeid=@EID and accrualcode='term leave') as termLeave, 
                                                            (select amount from dbo.accrualimportstage where employeeid=@EID and accrualcode='floating holiday') as FHh,
                                                             (select EffectiveDate from dbo.accrualimportstage where employeeid=@EID and accrualcode='personal leave') as EffectiveDate", conn))
                    {

                        cmd.CommandType = CommandType.Text;

                        cmd.Parameters.Add("@EID", SqlDbType.VarChar).Value = EID;

                        conn.Open();

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(result);
                            da.Dispose();

                        }

                    }

                }


            }
            catch
            {
            
                return null;
            }
            return result;

        }
    }
}