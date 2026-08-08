using CasoPractico1.Abstracciones.AccesoADatos.Habitaciones.ListadoHabitacion;
using CasoPractico1.Abstracciones.AccesoADatos.Habitaciones.ListarReservaPorHabitacion;
using CasoPractico1.Abstracciones.LogicaDeNegocios.Habitaciones.ListarReservaPorHabitacion;
using CasoPractico1.Abstracciones.ModelosParaUI.Habitaciones;
using CasoPractico1.AccesoADatos.Habitaciones.ListadoHabitacion;
using CasoPractico1.AccesoADatos.Habitaciones.ListarReservaPorHabitacion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CasoPractico1.LogicaDeNegocio.Habitaciones.ListarReservaPorHabitacion
{
    public class ListarReservaPorHabitacionLN : IListarReservaPorHabitacionLN
    {
        private readonly IListarReservaPorHabitacionAD _obtenerListaDeReservasAD;

        public ListarReservaPorHabitacionLN()
        {
            _obtenerListaDeReservasAD = new ListarReservaPorHabitacionAD();
        }
        public List<ReservaAdministrativaDto> Obtener(int Id_Habitacion)
        {
            List<ReservaAdministrativaDto> laListaDeReservas = _obtenerListaDeReservasAD.Obtener(Id_Habitacion);
            return laListaDeReservas;
        }
    }
}
