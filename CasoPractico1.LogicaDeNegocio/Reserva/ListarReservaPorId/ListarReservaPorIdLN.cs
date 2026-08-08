using CasoPractico1.Abstracciones.AccesoADatos.Reserva.ListarReservaPorId;
using CasoPractico1.Abstracciones.LogicaDeNegocios.Reserva.ListarReservaPorId;
using CasoPractico1.Abstracciones.ModelosParaUI.Habitaciones;
using CasoPractico1.AccesoADatos.Habitaciones.HabitacionPorId;
using CasoPractico1.AccesoADatos.Reserva.ListarReservaPorId;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CasoPractico1.LogicaDeNegocio.Reserva.ListarReservaPorId
{
    public class ListarReservaPorIdLN : IListarReservaPorIdLN
    {
        private ListarReservaPorIdAD _obtenerReservaPorIdAD;

        public ListarReservaPorIdLN()
        {
            _obtenerReservaPorIdAD = new ListarReservaPorIdAD();
        }

        public ReservaDto Obtener(int idDeLaReservaABuscar)
        {
            ReservaDto laReservaEnBaseDeDatos = _obtenerReservaPorIdAD.Obtener(idDeLaReservaABuscar);

            return laReservaEnBaseDeDatos;
        }
    }
}
