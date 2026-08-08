using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CasoPractico1.Abstracciones.ModelosParaUI.Habitaciones
{
    public class HabitacionesDto
    {
        public int id { get; set; }
        [Display(Name = "Codigo de Habitacion")]
        public string codigo { get; set; }
        [Display(Name = "Nombre")]
        public string nombre { get; set; }
        [Display(Name = "Ubicacion")]
        public string ubicacion { get; set; }
        [Display(Name = "Cantidad Huespedes")]
        public int cantHuespedes { get; set; }
        [Display(Name = "Cantidad Camas")]
        public int cantCamas { get; set; }
        [Display(Name = "Cantidad Baños")]
        public int cantBanos { get; set; }
        [Display(Name = "Encargado Limpieza")]
        public string responsableLimpieza { get; set; }
        [Display(Name = "Costo Limpieza")]
        public decimal costoLimpieza { get; set; }
        [Display(Name = "Costo Reserva")]
        public decimal costoReserva { get; set; }
        [Display(Name = "Tipo Habitacion")]
        public int tipoHabitacion { get; set; }
        [Display(Name = "Fecha Registro")]
        public DateTime fechaDeRegistro { get; set; }
        [Display(Name = "Fecha Modificacion")]
        public DateTime? fechaDeModificacion { get; set; }
        [Display(Name = "Estado")]
        public bool estado { get; set; }
    }
}
