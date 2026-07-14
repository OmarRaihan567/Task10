using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace SalesDatabase.Models
{
    public class Store
    {
        public int Id { get; set; }
        [MaxLength(80)]
        public string Name { get; set; }
        public decimal Sales { get; set; }
    }
}
