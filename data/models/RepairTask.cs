using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TechService.data.models
{
    public class RepairTask
    {
        [Key]
        [Required]
        public int Id { get; set; }

        [Required]
        [ForeignKey(nameof(RepairOrderId))]
        public int RepairOrderId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Description { get; set; }

        [Required]
        [Precision(10, 2)]
        public decimal Price { get; set; }

        public RepairOrder RepairOrder { get; set; }
    }
}
