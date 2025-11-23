using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ass1.Models
{
    internal class Department
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public DateTime Hiring_Date { get; set; }
        public int Ins_Id { get; set; }

        #region Data Annotations Way
        //public int Id { get; set; }

        //[Required]
        //public string Name { get; set; }

        //public DateTime Hiring_Date { get; set; }

        //[Column("Ins_Id")]
        //public int InstructorId { get; set; }
        #endregion
    }
}
