namespace LeaveSell
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("GrandFatheredInLeaveBank")]
    public partial class GrandFatheredInLeaveBank
    {
        [Column("Last Name")]
        [StringLength(50)]
        public string Last_Name { get; set; }

        [Column("First Name")]
        [StringLength(50)]
        public string First_Name { get; set; }

        [StringLength(50)]
        public string EEID { get; set; }

        public int ID { get; set; }
    }
}
