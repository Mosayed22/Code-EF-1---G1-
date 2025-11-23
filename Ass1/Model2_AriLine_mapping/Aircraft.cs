using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ass1.Model2_AriLine_mapping
{
    internal class Aircraft
    {
        public int Id { get; set; }
        public int Capacity { get; set; }
        public string? Model { get; set; }
        public string? Maj_Pilot { get; set; }
        public string? Assistant { get; set; }
        public string? Host1 { get; set; }
        public string? Host2 { get; set; }
        public int AL_Id { get; set; }

        #region Data Annotations Way
        //[Key]
        //public int Id { get; set; }
        //public int Capacity { get; set; }
        //public string Model { get; set; }
        //public string Maj_Pilot { get; set; }
        //public string Assistant { get; set; }
        //public string Host1 { get; set; }
        //public string Host2 { get; set; }
        //[Column("AL_Id")]
        //public int AirlineId { get; set; }
        #endregion
    }
}
