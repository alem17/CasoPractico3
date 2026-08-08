using CasoPractico1.Abstracciones.AccesoADatos.Reserva.ListarReservaPorId;
using CasoPractico1.Abstracciones.ModelosParaUI.Habitaciones;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CasoPractico1.AccesoADatos.Reserva.ListarReservaPorId
{
    public class ListarReservaPorIdAD : IListarReservaPorIdAD
    {
        private Contexto _elContexto;
        public ListarReservaPorIdAD()
        {
            _elContexto = new Contexto();
        }
        public ReservaDto Obtener(int idDeLaReservaABuscar)
        {
            ReservaDto laReservaEnBaseDeDatos =
                                                (from reservacion in _elContexto.Reservacione
                                                 join habitacion in _elContexto.Habitacione
                                                     on reservacion.IdHabitacion equals habitacion.id
                                                 where reservacion.Id == idDeLaReservaABuscar
                                                 select new ReservaDto
                                                 {
                                                     
                                                     NombreDeLaPersona = reservacion.NombreDeLaPersona,
                                                     Telefono = reservacion.Telefono,
                                                     Correo = reservacion.Correo,
                                                     Identificacion = reservacion.Identificacion,
                                                     FechaNacimiento = reservacion.FechaNacimiento,
                                                     Direccion = reservacion.Direccion,

                                                   
                                                     id = habitacion.id,
                                                     tipoHabitacion = habitacion.tipoHabitacion,
                                                     cantHuespedes = habitacion.cantHuespedes,
                                                     costoReserva = habitacion.costoReserva,

                                                     
                                                     FechaInicioReserva = reservacion.FechaInicioReserva,
                                                     FechaFinReserva = reservacion.FechaFinReserva,
                                                     FechaDeRegistro = reservacion.FechaDeRegistro
                                                 }).FirstOrDefault();
            return laReservaEnBaseDeDatos;
        }

    }
}
