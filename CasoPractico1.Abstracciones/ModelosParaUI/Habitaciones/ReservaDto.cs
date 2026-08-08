using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CasoPractico1.Abstracciones.ModelosParaUI.Habitaciones
{
    public class ReservaDto
    {
        [Display(Name = "Nombre de la Persona")]
        public string NombreDeLaPersona { get; set; }
        [Display(Name = "Teléfono")]
        public string Telefono { get; set; }

        [Display(Name = "Correo")]
        public string Correo { get; set; }
        [Display(Name = "Identificación")]
        public string Identificacion { get; set; }
        [Display(Name = "Fecha de Nacimiento")]
        public DateTime FechaNacimiento { get; set; }
        [Display(Name = "Dirección")]
        public string Direccion { get; set; }
        [Display(Name = "Codigo de Habitacion")]
        public int id { get; set; }
        
        [Display(Name = "Tipo Habitacion")]
        public int tipoHabitacion { get; set; }
        [Display(Name = "Cantidad Huespedes")]
        public int cantHuespedes { get; set; }
        [Display(Name = "Costo Reserva")]
        public decimal costoReserva { get; set; }

        [Display(Name = "Fecha de Inicio de Reserva")]
        public DateTime FechaInicioReserva { get; set; }

        [Display(Name = "Fecha de Fin de Reserva")]
        public DateTime FechaFinReserva { get; set; }

        [Display(Name = "Fecha de Registro")]
        public DateTime FechaDeRegistro { get; set; }
    }
}
