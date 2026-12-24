using LeaveSell.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace LeaveSell.Context
{
    public class LeaveBankLogContext : DbContext
    {
        public LeaveBankLogContext() : base()
        {

        }

        public virtual DbSet<LeaveBankModel> LSM { get; set; }

     




    }


}

