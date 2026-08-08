using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CasoPractico1.Abstracciones.ModelosParaUI.Habitaciones
{
    public class ReservaAdministrativaDto
    {
        [Display(Name = "ID Reserva")]
        public int Id { get; set; }

        [Display(Name = "Nombre de la Persona")]
        public string NombreDeLaPersona { get; set; }

        [Display(Name = "Identificación")]
        public string Identificacion { get; set; }

        [Display(Name = "Teléfono")]
        public string Telefono { get; set; }

        [Display(Name = "Correo")]
        public string Correo { get; set; }

        [Display(Name = "Fecha de Nacimiento")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime FechaNacimiento { get; set; }

        [Display(Name = "Dirección")]
        public string Direccion { get; set; }

        [Display(Name = "Monto Total")]
        public decimal MontoTotal { get; set; }

        [Display(Name = "Fecha Inicio Reserva")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime FechaInicioReserva { get; set; }

        [Display(Name = "Fecha Fin Reserva")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime FechaFinReserva { get; set; }

        [Display(Name = "Fecha de Registro")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime FechaDeRegistro { get; set; }

        [Display(Name = "ID Habitación")]
        public int IdHabitacion { get; set; }

        [Display(Name = "Costo Reserva")]
        public decimal CostoDeReserva { get; set; }

        [Display(Name = "Costo Limpieza")]
        public decimal CostoDeLimpieza { get; set; }

    }
}
