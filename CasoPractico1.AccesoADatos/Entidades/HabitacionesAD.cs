using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CasoPractico1.AccesoADatos.Entidades
{
    [Table("HABITACIONES")]
    public class HabitacionesAD
    {
        [Column("Id")]
        public int id { get; set; }
        [Column("CodigoDeHabitacion")]
        public string codigo { get; set; }
        [Column("NombreDeHabitacion")]
        public string nombre { get; set; }
        [Column("Ubicacion")]
        public string ubicacion { get; set; }
        [Column("CantidadDeHuespedesPermitidos")]
        public int cantHuespedes { get; set; }
        [Column("CantidadDeCamas")]
        public int cantCamas { get; set; }
        [Column("CantidadDeBanos")]
        public int cantBanos { get; set; }
        [Column("EncargadoDeLimpieza")]
        public string responsableLimpieza { get; set; }
        [Column("CostoDeLimpieza")]
        public decimal costoLimpieza { get; set; }
        [Column("CostoDeReserva")]
        public decimal costoReserva { get; set; }
        [Column("TipoDeHabitacion")]
        public int tipoHabitacion { get; set; }
        [Column("FechaDeRegistro")]
        public DateTime fechaDeRegistro { get; set; }
        [Column("FechaDeModificacion")]
        public DateTime? fechaDeModificacion { get; set; }
        [Column("Estado")]
        public bool estado { get; set; }
    }
}
