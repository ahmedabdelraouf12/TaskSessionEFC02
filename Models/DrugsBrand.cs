using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskSessionEFC02.Models
{
    internal class DrugsBrand
    {
        [Key]
        public int Code { get; set; }
        [MaxLength(50, ErrorMessage = " Name of Brand must less than 50")]

        public string ?Brand { get; set; }
    }
}
