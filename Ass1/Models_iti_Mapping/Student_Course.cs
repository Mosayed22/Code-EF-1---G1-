using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ass1.Models
{
    internal class Student_Course
    {
        public int Stud_Id { get; set; }
        public int Course_Id { get; set; }
        public decimal Grade { get; set; }

        #region Data Annotations Way
        //public int Stud_Id { get; set; }
        //public int Course_Id { get; set; }
        //public decimal Grade { get; set; }
        #endregion
    }
}
