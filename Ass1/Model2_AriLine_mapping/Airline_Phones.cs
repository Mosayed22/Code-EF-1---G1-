using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ass1.Model2_AriLine_mapping
{
    internal class Airline_Phones
    {
        public int AL_Id { get; set; }
        public string? Phones { get; set; }

        #region Data Annotations Way
        //[Key]
        //[Column("AL_Id")]
        //public int AirlineId { get; set; }
        //public string Phones { get; set; }
        #endregion
    }
}
