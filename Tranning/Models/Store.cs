using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Tranning.Models
{
    [PrimaryKey(nameof(StoreId))]
    internal class Store
    {
        public int StoreId { get; set; }

        [Column(TypeName = "nvarchar(80)")]
        public string Name { get; set; }
        public int Sales { get; set; }

    }
}
