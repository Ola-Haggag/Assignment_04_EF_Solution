using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_04_EF.Models
{
    public class Transaction
    {
        public int TransactionNumber { get; set; }
        public DateTime TransactionDate { get; set; }
        public decimal Amount { get; set; }
        [Required]
        public string TransactionType { get; set; }
        public string Note { get; set; }
        [Required]
        public string AccountNumber { get; set; }
        public Account Account { get; set; }
    }
}
