using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EXAMEN_OVANDO_MANUEL_COX_DAYANA.Models
{
   
    public class Reserva
    {
        public int Id { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime FechaInicio { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime FechaFin { get; set; }

        // FK Usuario (Identity)
        [Required]
        public string UsuarioId { get; set; }

        // FK Hotel
        [Required]
        public int HotelId { get; set; }

        // Navegación
        [ForeignKey("UsuarioId")]
        public ApplicationUser Usuario { get; set; }

        [ForeignKey("HotelId")]
        public Hotel Hotel { get; set; }
    }
}
