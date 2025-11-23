using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ass1.Model2_AriLine_mapping
{
    internal class Emp_qualifications
    {
        public int Emp_Id { get; set; }
        public string? Qualifications { get; set; }

        #region Data Annotations Way
        //[Key]
        //[Column("Emp_Id")]
        //public int EmployeeId { get; set; }
        //public string Qualifications { get; set; }
        #endregion
    }
}
