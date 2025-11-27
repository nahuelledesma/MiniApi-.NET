using System;
using System.ComponentModel.DataAnnotations;

namespace MiniApi.Models
{
    public class Product
    {
        public int Id { get; set; }

        // Nombre obligatorio
        [Required]
        [StringLength(100)]
        public required string Name { get; set; } = string.Empty;

        // Descripción opcional
        [StringLength(500)]
        public string? Description { get; set; }

        [Range(1,1000000)]
        public decimal Price { get; set; }

        [Range(0, int.MaxValue)]
        public int Stock { get; set; }

        public bool IsActive { get; set; } = true;

        // Inicializado por defecto a la hora UTC actual
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
