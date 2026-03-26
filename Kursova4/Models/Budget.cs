using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Kursova4.Models
{
    public class Budget
    {
        public int Id { get; set; }

        [Required]
        public string? Name { get; set; }

        public decimal Amount { get; set; }

        public DateTime Date { get; set; }

        public bool IsIncome { get; set; }

        public int CategoryId { get; set; }

        [ForeignKey("CategoryId")]
        public Categories? Category { get; set; }

        public string FlowType
        {
            get
            {
                return IsIncome ? "Дохід" : "Витрата";
            }
        }
    }
}
