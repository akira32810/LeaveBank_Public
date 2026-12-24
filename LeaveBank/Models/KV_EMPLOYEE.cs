namespace LeaveSell
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class KV_EMPLOYEE
    {
        [Key]
        [Column(Order = 0)]
        [StringLength(3)]
        public string company { get; set; }

        [Key]
        [Column(Order = 1)]
        [StringLength(30)]
        public string deptname { get; set; }

        [Key]
        [Column(Order = 2)]
        [StringLength(10)]
        public string deptid { get; set; }

        [Key]
        [Column(Order = 3)]
        [StringLength(10)]
        public string run_id { get; set; }

        [Key]
        [Column(Order = 4)]
        [StringLength(50)]
        public string personfullname { get; set; }

        [Key]
        [Column(Order = 5)]
        [StringLength(11)]
        public string personnum { get; set; }

        [Key]
        [Column(Order = 6)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int personid { get; set; }

        [StringLength(10)]
        public string orig_hire { get; set; }

        [Key]
        [Column(Order = 7)]
        [StringLength(1)]
        public string emp_status { get; set; }

        [Key]
        [Column(Order = 8)]
        [StringLength(1)]
        public string emp_type { get; set; }

        [Key]
        [Column(Order = 9)]
        [StringLength(3)]
        public string paygroup { get; set; }

        [Key]
        [Column(Order = 10)]
        [StringLength(1)]
        public string overtime { get; set; }

        [Key]
        [Column(Order = 11)]
        [StringLength(10)]
        public string chk_sort { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? std_hours { get; set; }

        public decimal? sck_hrs_avail { get; set; }

        public decimal? per_hrs_avail { get; set; }

        [StringLength(10)]
        public string ppstart { get; set; }

        [StringLength(10)]
        public string ppend { get; set; }

        [StringLength(10)]
        public string cpstart { get; set; }

        [StringLength(10)]
        public string cpend { get; set; }

        [StringLength(254)]
        public string commenttext { get; set; }

        public int? ppcount { get; set; }

        public int? cpcount { get; set; }

        [StringLength(10)]
        public string pp_runid { get; set; }

        [StringLength(10)]
        public string cp_runid { get; set; }

        [Column(TypeName = "numeric")]
        public decimal? flh_used { get; set; }
    }
}
