using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace EXAMEN_OVANDO_MANUEL_COX_DAYANA.Models
{
    public class Hotel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio")]
        [StringLength(100)]
        public string Nombre { get; set; }

        [Required(ErrorMessage = "La dirección es obligatoria")]
        [StringLength(200)]
        public string Direccion { get; set; }

        [Required]
        [Range(1, 10000, ErrorMessage = "El precio debe ser mayor a 0")]
        public decimal PrecioPorNoche { get; set; }

        [StringLength(500)]
        public string Descripcion { get; set; }

        // Relación: un hotel tiene muchas reservas
        public ICollection<Reserva> Reservas { get; set; }
    }
}

