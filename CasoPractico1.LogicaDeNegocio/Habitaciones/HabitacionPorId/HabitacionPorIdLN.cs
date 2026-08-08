using CasoPractico1.Abstracciones.LogicaDeNegocios.Habitaciones.HabitacionPorId;
using CasoPractico1.Abstracciones.ModelosParaUI.Habitaciones;
using CasoPractico1.AccesoADatos.Habitaciones.HabitacionPorId;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CasoPractico1.LogicaDeNegocio.Habitaciones.HabitacionPorId
{
    public class HabitacionPorIdLN : IHabitacionPorIdLN
    {
        private HabitacionPorIdAD _obtenerHabitacionPorIdAD;

        public HabitacionPorIdLN()
        {
            _obtenerHabitacionPorIdAD = new HabitacionPorIdAD();
        }

        public HabitacionesDto Obtener(int idDeHabitacionABuscar)
        {
            HabitacionesDto laHabitacionEnBaseDeDatos = _obtenerHabitacionPorIdAD.Obtener(idDeHabitacionABuscar);

            return laHabitacionEnBaseDeDatos;
        }

    }
}
