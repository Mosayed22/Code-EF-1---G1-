using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ass1.Models
{
    internal class Topic
    {
        public int Id { get; set; }
        public string? Name { get; set; }

        #region Data Annotations Way
        //[Key]
        //public int Id { get; set; }
        //public string Name { get; set; }
        #endregion
    }
}
