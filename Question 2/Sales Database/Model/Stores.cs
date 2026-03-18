using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Sales_Database.Model
{
    internal class Stores
    {
        [Key]
        public int StoreId { get; set; }
        [Column(TypeName = "nvarchar(80)")]
        public string Name { get; set; }

        public ICollection<Sales> sales { get; } = new List<Sales>();
    }
}
