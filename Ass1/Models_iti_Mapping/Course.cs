using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ass1.Models
{
    internal class Course
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public int Duration { get; set; }
        public string? Description { get; set; }
        public int Top_Id { get; set; }

        #region Data Annotations Way
        //[Key]
        //public int Id { get; set; }

        //public string Name { get; set; }
        //public int Duration { get; set; }
        //public string Description { get; set; }

        //[Column("Top_Id")]
        //public int TopicId { get; set; }
        #endregion
    }
}
