using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ass1.Model2_AriLine_mapping
{
    internal class Aircraft_Routes
    {
        public int AC_Id { get; set; }
        public int Route_Id { get; set; }
        public DateTime Departure { get; set; }
        public int Num_Of_Pass { get; set; }
        public decimal Price { get; set; }
        public DateTime Arrival { get; set; }

        #region Data Annotation Way
        //[Key]
        //[Column("AC_Id")]
        //public int AircraftId { get; set; }

        //public int Route_Id { get; set; }
        //public DateTime Departure { get; set; }
        //public int Num_Of_Pass { get; set; }
        //public decimal Price { get; set; }
        //public DateTime Arrival { get; set; }
        #endregion
    }
}
