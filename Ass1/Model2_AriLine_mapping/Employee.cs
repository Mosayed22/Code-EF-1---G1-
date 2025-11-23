using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ass1.Model2_AriLine_mapping
{
    internal class Employee
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Address { get; set; }
        public string? Gender { get; set; }
        public string? Position { get; set; }
        public int BD_Year { get; set; }
        public int BD_Month { get; set; }
        public int BD_Day { get; set; }
        public int AL_Id { get; set; }

        #region Data Annotations Way
        //[Key]
        //public int Id { get; set; }

        //public string Name { get; set; }
        //public string Address { get; set; }
        //public string Gender { get; set; }
        //public string Position { get; set; }
        //public int BD_Year { get; set; }
        //public int BD_Month { get; set; }
        //public int BD_Day { get; set; }

        //[Column("AL_Id")]
        //public int AirlineId { get; set; }
        #endregion
    }
}
