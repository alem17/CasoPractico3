using CasoPractico1.Abstracciones.AccesoADatos.Habitaciones.HabitacionPorId;
using CasoPractico1.Abstracciones.ModelosParaUI.Habitaciones;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CasoPractico1.AccesoADatos.Habitaciones.HabitacionPorId
{
    public class HabitacionPorIdAD : IHabitacionPorIdAD
    {
        private Contexto _elContexto;
        public HabitacionPorIdAD()
        {
            _elContexto = new Contexto();
        }
        public HabitacionesDto Obtener(int idDeLaHabitacionABuscar)
        {
            HabitacionesDto laHabitacionEnBaseDeDatos = (from habitacion in _elContexto.Habitacione
                                                         where habitacion.id == idDeLaHabitacionABuscar
                                                         select new HabitacionesDto
                                                         {
                                                             id = habitacion.id,
                                                             codigo = habitacion.codigo,
                                                             nombre = habitacion.nombre,
                                                             cantHuespedes = habitacion.cantHuespedes,
                                                             cantCamas = habitacion.cantCamas,
                                                             cantBanos = habitacion.cantBanos,
                                                             ubicacion = habitacion.ubicacion,
                                                             responsableLimpieza = habitacion.responsableLimpieza,
                                                             tipoHabitacion = habitacion.tipoHabitacion,
                                                             costoLimpieza = habitacion.costoLimpieza,
                                                             costoReserva = habitacion.costoReserva,
                                                             fechaDeRegistro = habitacion.fechaDeRegistro,
                                                             fechaDeModificacion = habitacion.fechaDeModificacion,
                                                             estado = habitacion.estado
                                                         }).FirstOrDefault();
            return laHabitacionEnBaseDeDatos;
        }
    }
}

