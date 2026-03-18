using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Sales_Database.Model
{
    internal class Customers
    {
        [Key]
        public int CustomerId { get; set; }
        [Column(TypeName ="nvarchar(100)")]
        public string Name { get; set; }

        [MaxLength(80)]
        [Unicode(false)]
        public string Email { get; set; }
        public string CreditCardNumber { get; set; }

        public ICollection<Sales> sales { get; } = new List<Sales>();
    }
}
