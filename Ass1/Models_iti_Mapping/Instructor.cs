using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ass1.Models
{
    internal class Instructor
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Address { get; set; }
        public decimal Bouns { get; set; }
        public decimal Salary { get; set; }
        public decimal Hour_Rate { get; set; }
        public int Dep_Id { get; set; }

        #region Data Annotations Way
        //[Key]
        //public int Id { get; set; }

        //public string Name { get; set; }
        //public string Address { get; set; }
        //public decimal Bouns { get; set; }
        //public decimal Salary { get; set; }
        //public decimal Hour_Rate { get; set; }

        //[Column("Dep_Id")]
        //public int DepartmentId { get; set; }
        #endregion
    }
}
