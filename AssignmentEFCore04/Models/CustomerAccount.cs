using System;
using System.Collections.Generic;
using System.Text;

namespace AssignmentEFCore04.Models
{
    public class CustomerAccount
    {
        public int CustomerId { get; set; }                
        public Customer Customer { get; set; } = null!;

        public string AccountNumber { get; set; } = string.Empty;   
        public Account Account { get; set; } = null!;

        public OwnershipType OwnershipType { get; set; }    
        public DateTime OwnershipStartDate { get; set; }
        public AccountStatus AccountStatus { get; set; }    
    }
}
