using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ass1.Model2_AriLine_mapping
{
    internal class Transaction
    {
        public int Id { get; set; }
        public string? Description { get; set; }
        public decimal Amout { get; set; }
        public DateTime Date { get; set; }
        public int AL_Id { get; set; }

        #region Data Annotations Way
        //[Key]
        //public int Id { get; set; }
        //public string Description { get; set; }
        //public decimal Amout { get; set; }
        //public DateTime Date { get; set; }

        //[Column("AL_Id")]
        //public int AirlineId { get; set; }
        #endregion
    }
}
