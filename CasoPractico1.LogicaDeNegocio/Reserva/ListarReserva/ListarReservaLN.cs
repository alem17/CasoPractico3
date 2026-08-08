using CasoPractico1.Abstracciones.AccesoADatos.Habitaciones.ListadoHabitacion;
using CasoPractico1.Abstracciones.AccesoADatos.Reserva.ListarReserva;
using CasoPractico1.Abstracciones.LogicaDeNegocios.Reserva.ListarReserva;
using CasoPractico1.Abstracciones.ModelosParaUI.Habitaciones;
using CasoPractico1.AccesoADatos.Habitaciones.ListadoHabitacion;
using CasoPractico1.AccesoADatos.Reserva.ListarReserva;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CasoPractico1.LogicaDeNegocio.Reserva.ListarReserva
{
    public class ListarReservaLN : IListarReservaLN
    {
        private readonly IListarReservaAD _obtenerListaDeReservaAD;

        public ListarReservaLN()
        {
            _obtenerListaDeReservaAD = new ListarReservaAD();
        }
        public List<HabitacionesDto> Obtener()
        {
            List<HabitacionesDto> laListaDeHabitaciones = _obtenerListaDeReservaAD.Obtener();
            return laListaDeHabitaciones;
        }

    }
}
