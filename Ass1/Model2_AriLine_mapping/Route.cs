using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ass1.Model2_AriLine_mapping
{
    internal class Route
    {
        public int Id { get; set; }
        public int Distance { get; set; }
        public string? Destination { get; set; }
        public string? Origin { get; set; }
        public string? Classification { get; set; }

        #region Data Annotation Way
        //[Key]
        //public int Id { get; set; }
        //public int Distance { get; set; }
        //public string Destination { get; set; }
        //public string Origin { get; set; }
        //public string Classification { get; set; }
        #endregion
    }
}
