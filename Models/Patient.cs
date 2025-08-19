using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskSessionEFC02.Models
{
    internal class Patient
    {
        [Key]
        public int Id { get; set; }
        [MaxLength(50,ErrorMessage =" Name of Patient must less than 50")]
        
        public string? Name { get; set; }
        [MaxLength(50, ErrorMessage = " Name of DOB must less than 50")]

        public string? DOB { get; set; }
    }
}
