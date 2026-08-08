using CasoPractico1.Abstracciones.ModelosParaUI.Habitaciones;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CasoPractico1.Abstracciones.LogicaDeNegocios.Habitaciones.HabitacionPorId
{
    public interface IHabitacionPorIdLN
    {
        HabitacionesDto Obtener(int idDeHabitacionABuscar);
    }
}
