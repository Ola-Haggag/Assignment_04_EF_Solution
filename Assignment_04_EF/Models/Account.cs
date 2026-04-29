using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_04_EF.Models
{
    public class Account
    {
        public string AccountNumber { get; set; }
        [Required]
        public string AccountType { get; set; }
        public DateTime OpeningDate { get; set; }
        public decimal CurrentBalance { get; set; }
        [Required]
        public string BranchCode { get; set; }
        public Branch Branch { get; set; }
        public ICollection<Transaction> Transactions { get; set; }
        public ICollection<AccountCustomer> AccountCustomers { get; set; }
    
     }
}
