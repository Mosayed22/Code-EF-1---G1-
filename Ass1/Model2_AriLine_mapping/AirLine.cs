using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ass1.Model2_AriLine_mapping
{
    internal class AirLine
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Address { get; set; }
        public string? Cont_Person { get; set; }

        #region Data Annotations Way
        //[Key]
        //public int Id { get; set; }
        //public string Name { get; set; }
        //public string Address { get; set; }

        //[Column("Cont_person")]
        //public string ContactPerson { get; set; }
        #endregion
    }
}
