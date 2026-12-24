namespace LeaveSell
{
    using System;
    using System.Data.Entity;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Linq;

    public partial class GrandFatheredInContext : DbContext
    {
        public GrandFatheredInContext()
            : base("LeaveBankLogContext")
        {
        }

        public virtual DbSet<GrandFatheredInLeaveBank> GrandFatheredInLeaveBanks { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<GrandFatheredInLeaveBank>()
                .Property(e => e.Last_Name)
                .IsUnicode(false);

            modelBuilder.Entity<GrandFatheredInLeaveBank>()
                .Property(e => e.First_Name)
                .IsUnicode(false);

            modelBuilder.Entity<GrandFatheredInLeaveBank>()
                .Property(e => e.EEID)
                .IsUnicode(false);
        }
    }
}
