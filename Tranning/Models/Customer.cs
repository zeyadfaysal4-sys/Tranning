using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Tranning.Models
{
    [PrimaryKey(nameof(CustomerID))]
    internal class Customer
    {
        public int CustomerID { get; set; }

        [Column(TypeName = "nvarchar(100)") ]
        public string CustomerName { get; set; }

        [Column(TypeName = "varchar(80)")]
        public string CustomerEmail { get; set; }

        public string CreaditCardNumber { get; set; }

        public int Sales { get; set; }

    }
}
