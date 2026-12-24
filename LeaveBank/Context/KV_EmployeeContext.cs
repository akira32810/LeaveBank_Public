namespace LeaveSell
{
    using System;
    using System.Data.Entity;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Linq;

    public partial class KV_EmployeeContext : DbContext
    {
        public KV_EmployeeContext()
            :base("name=KronosContext")
          //  : base("name=KV_EmployeeContext")
        {
        }

        public virtual DbSet<KV_EMPLOYEE> KV_EMPLOYEE { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<KV_EMPLOYEE>()
                .Property(e => e.company)
                .IsUnicode(false);

            modelBuilder.Entity<KV_EMPLOYEE>()
                .Property(e => e.deptname)
                .IsUnicode(false);

            modelBuilder.Entity<KV_EMPLOYEE>()
                .Property(e => e.deptid)
                .IsUnicode(false);

            modelBuilder.Entity<KV_EMPLOYEE>()
                .Property(e => e.run_id)
                .IsUnicode(false);

            modelBuilder.Entity<KV_EMPLOYEE>()
                .Property(e => e.personfullname)
                .IsUnicode(false);

            modelBuilder.Entity<KV_EMPLOYEE>()
                .Property(e => e.personnum)
                .IsUnicode(false);

            modelBuilder.Entity<KV_EMPLOYEE>()
                .Property(e => e.orig_hire)
                .IsUnicode(false);

            modelBuilder.Entity<KV_EMPLOYEE>()
                .Property(e => e.emp_status)
                .IsUnicode(false);

            modelBuilder.Entity<KV_EMPLOYEE>()
                .Property(e => e.emp_type)
                .IsUnicode(false);

            modelBuilder.Entity<KV_EMPLOYEE>()
                .Property(e => e.paygroup)
                .IsUnicode(false);

            modelBuilder.Entity<KV_EMPLOYEE>()
                .Property(e => e.overtime)
                .IsUnicode(false);

            modelBuilder.Entity<KV_EMPLOYEE>()
                .Property(e => e.chk_sort)
                .IsUnicode(false);

            modelBuilder.Entity<KV_EMPLOYEE>()
                .Property(e => e.std_hours)
                .HasPrecision(6, 0);

            modelBuilder.Entity<KV_EMPLOYEE>()
                .Property(e => e.sck_hrs_avail)
                .HasPrecision(8, 2);

            modelBuilder.Entity<KV_EMPLOYEE>()
                .Property(e => e.per_hrs_avail)
                .HasPrecision(8, 2);

            modelBuilder.Entity<KV_EMPLOYEE>()
                .Property(e => e.ppstart)
                .IsUnicode(false);

            modelBuilder.Entity<KV_EMPLOYEE>()
                .Property(e => e.ppend)
                .IsUnicode(false);

            modelBuilder.Entity<KV_EMPLOYEE>()
                .Property(e => e.cpstart)
                .IsUnicode(false);

            modelBuilder.Entity<KV_EMPLOYEE>()
                .Property(e => e.cpend)
                .IsUnicode(false);

            modelBuilder.Entity<KV_EMPLOYEE>()
                .Property(e => e.commenttext)
                .IsUnicode(false);

            modelBuilder.Entity<KV_EMPLOYEE>()
                .Property(e => e.pp_runid)
                .IsUnicode(false);

            modelBuilder.Entity<KV_EMPLOYEE>()
                .Property(e => e.cp_runid)
                .IsUnicode(false);

            modelBuilder.Entity<KV_EMPLOYEE>()
                .Property(e => e.flh_used)
                .HasPrecision(8, 2);
        }
    }
}
