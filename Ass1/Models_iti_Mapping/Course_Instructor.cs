using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ass1.Models
{
    internal class Course_Instructor
    {
        public int Course_Id { get; set; }
        public int Inst_Id { get; set; }
        public string? Evaluation { get; set; }

        #region Data Annotations Way
        //[Key]
        //public int Course_Id { get; set; }
        //public int Inst_Id { get; set; }
        //public string Evaluation { get; set; }
        #endregion
    }
}
