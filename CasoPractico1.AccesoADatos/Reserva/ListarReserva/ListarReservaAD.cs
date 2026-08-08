using CasoPractico1.Abstracciones.AccesoADatos.Reserva.ListarReserva;
using CasoPractico1.Abstracciones.ModelosParaUI.Habitaciones;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CasoPractico1.AccesoADatos.Reserva.ListarReserva
{
    public class ListarReservaAD : IListarReservaAD
    {
        private Contexto _elContexto;

        public ListarReservaAD()
        {
            _elContexto = new Contexto();
        }

        public List<HabitacionesDto> Obtener()
        {
            List<HabitacionesDto> laListaDeHabitaciones = (from habitacion in _elContexto.Habitacione
                                                           where habitacion.estado == true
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
