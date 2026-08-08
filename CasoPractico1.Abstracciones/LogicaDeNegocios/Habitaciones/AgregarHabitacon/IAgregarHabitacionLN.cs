using CasoPractico1.Abstracciones.ModelosParaUI.Habitaciones;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CasoPractico1.Abstracciones.LogicaDeNegocios.Habitaciones.AgregarHabitacon
{
    public interface IAgregarHabitacionLN
    {
        Task<int> Agregar(HabitacionesDto laHabitacionParaGuardar);
    }
}
