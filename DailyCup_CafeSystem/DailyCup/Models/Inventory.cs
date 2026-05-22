using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace DailyCup.Models
{
    public class Inventory
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal CurrentStock { get; set; }

        [Required]
        [Column(TypeName = "decimal(18,2)")]
        public decimal LowStockThreshold { get; set; }

        [Required]
        [StringLength(20)]
        public string Unit { get; set; } = string.Empty; // e.g., kg, L, pieces
    }
}
