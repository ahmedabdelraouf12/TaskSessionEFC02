using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskSessionEFC02.Models
{
    internal class Consultant
    {
        [Key]
        public int Id { get; set; }
        [MaxLength(50, ErrorMessage = " Name of Consultant must less than 50")]

        public string? Name { get; set; }
    }
}
