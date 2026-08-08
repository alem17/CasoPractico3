using CasoPractico1.Abstracciones.AccesoADatos.Habitaciones.ListadoHabitacion;
using CasoPractico1.Abstracciones.LogicaDeNegocios.Habitaciones.ListadoHabitacion;
using CasoPractico1.Abstracciones.ModelosParaUI.Habitaciones;
using CasoPractico1.AccesoADatos.Habitaciones.ListadoHabitacion;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CasoPractico1.LogicaDeNegocio.Habitaciones.ListadoHabitacion
{
    public class ListadoHabitacionLN : IListadoHabitacionLN
    {
        private readonly IListadoHabitacionAD _obtenerListaDeHabitacionesAD;

        public ListadoHabitacionLN()
        {
            _obtenerListaDeHabitacionesAD = new ListadoHabitacionAD();
        }
        public List<HabitacionesDto> Obtener()
        {
            List<HabitacionesDto> laListaDeHabitaciones = _obtenerListaDeHabitacionesAD.ObtenerHabitaciones();
            return laListaDeHabitaciones;
        }
    }
}
