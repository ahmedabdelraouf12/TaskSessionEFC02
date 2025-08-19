using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaskSessionEFC02.Models
{
    internal class NurseDrugPatient
    {
        public DateTime Date { get; set; }
        public DateTime time { get; set; }
        [MaxLength(50, ErrorMessage = " Dosage of patient must less than 50")]

        public string? Dosage { get; set; }
    }
}
