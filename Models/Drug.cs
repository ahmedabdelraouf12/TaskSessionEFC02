using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskSessionEFC02.Models
{
    internal class Drug
    {
        [Key]
        public int Code {  get; set; }
        [MaxLength(50, ErrorMessage = " Dosage of Drugs must less than 50")]

        public string? Dosage { get; set; }
    }
}
