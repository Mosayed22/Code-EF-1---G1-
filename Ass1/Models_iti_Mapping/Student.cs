using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ass1.Models
{
    internal class Student
    {
        public int Id { get; set; }
        public string? FName { get; set; }
        public string? LName { get; set; }
        public int Age { get; set; }
        public string? Address { get; set; }
        public int Dep_Id { get; set; }

        #region Data Annotations Way
        //public int Id { get; set; }

        //[Required]
        //public string FName { get; set; }

        //[Required]
        //public string LName { get; set; }

        //public int Age { get; set; }
        //public string Address { get; set; }

        //[Column("Dep_Id")]
        //public int DepartmentId { get; set; }
        #endregion
    }
}
