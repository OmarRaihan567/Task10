using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace SalesDatabase.Models
{
    public class Customer
    {
        public int Id { get; set; }
        [MaxLength(100)]
        public string Name { get; set; }
        [MaxLength(80)]
        [Unicode(false)]
        public string Email { get; set; }
        public string CreditCardNumber { get; set; }
        public decimal Sales { get; set; }
    }
}
