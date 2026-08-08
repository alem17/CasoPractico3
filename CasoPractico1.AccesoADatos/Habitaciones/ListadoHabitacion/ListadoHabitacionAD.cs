using CasoPractico1.Abstracciones.AccesoADatos.Habitaciones.ListadoHabitacion;
using CasoPractico1.Abstracciones.ModelosParaUI.Habitaciones;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static CasoPractico1.AccesoADatos.Habitaciones.ListadoHabitacion.ListadoHabitacionAD;

namespace CasoPractico1.AccesoADatos.Habitaciones.ListadoHabitacion
{
    public class ListadoHabitacionAD : IListadoHabitacionAD
    {
        private Contexto _elContexto;

        public ListadoHabitacionAD()
        {
            _elContexto = new Contexto();
        }

        public List<HabitacionesDto> ObtenerHabitaciones()
        {
            List<HabitacionesDto> laListaDeHabitaciones = (from habitacion in _elContexto.Habitacione
                                                         select new HabitacionesDto
                                                         {
                                                             id = habitacion.id,
                                                             codigo = habitacion.codigo,
                                                             nombre = habitacion.nombre,
                                                             ubicacion = habitacion.ubicacion,
                                                             cantHuespedes = habitacion.cantHuespedes,
                                                             cantCamas = habitacion.cantCamas,
                                                             cantBanos = habitacion.cantBanos,
                                                             responsableLimpieza = habitacion.responsableLimpieza,
                                                             costoLimpieza = habitacion.costoLimpieza,
                                                             costoReserva = habitacion.costoReserva,
                                                             tipoHabitacion = habitacion.tipoHabitacion,
                                                             fechaDeRegistro = habitacion.fechaDeRegistro,
                                                             fechaDeModificacion = habitacion.fechaDeModificacion,
                                                             estado = habitacion.estado
                                                         }).ToList();
            return laListaDeHabitaciones;
        }
        
    }
}
