using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Tranning.Models
{
    [PrimaryKey(nameof(ProductId))]
    internal class Product
    {
        public int ProductId { get; set; }

        [Column(TypeName = "nvarchar(50)")]
        public string Name { get; set; }

        public double Quantity { get; set; }

        public int Price { get; set; }

        public int Sales { get; set; }

    }
}
