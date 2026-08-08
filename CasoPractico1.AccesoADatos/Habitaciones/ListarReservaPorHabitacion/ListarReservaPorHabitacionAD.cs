using CasoPractico1.Abstracciones.AccesoADatos.Habitaciones.ListarReservaPorHabitacion;
using CasoPractico1.Abstracciones.ModelosParaUI.Habitaciones;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CasoPractico1.AccesoADatos.Habitaciones.ListarReservaPorHabitacion
{
    public class ListarReservaPorHabitacionAD : IListarReservaPorHabitacionAD
    {
        private Contexto _elContexto;

        public ListarReservaPorHabitacionAD()
        {
            _elContexto = new Contexto();
        }

        public List<ReservaAdministrativaDto> Obtener(int Id_Habitacion)
        {
            List<ReservaAdministrativaDto> laListaDeReservas = (from Reservacione in _elContexto.Reservacione where Reservacione.IdHabitacion == Id_Habitacion
                                                                select new ReservaAdministrativaDto
                                                                {
                                                                    Id = Reservacione.Id,
                                                                    NombreDeLaPersona = Reservacione.NombreDeLaPersona,
                                                                    Identificacion = Reservacione.Identificacion,
                                                                    Telefono = Reservacione.Telefono,
                                                                    Correo = Reservacione.Correo,
                                                                    FechaNacimiento = Reservacione.FechaNacimiento,
                                                                    Direccion = Reservacione.Direccion,
                                                                    MontoTotal = Reservacione.MontoTotal,
                                                                    FechaInicioReserva = Reservacione.FechaInicioReserva,
                                                                    FechaFinReserva = Reservacione.FechaFinReserva,
                                                                    FechaDeRegistro = Reservacione.FechaDeRegistro,
                                                                    IdHabitacion = Reservacione.IdHabitacion
                                                                }).ToList();
            return laListaDeReservas;
        }
    }
}
